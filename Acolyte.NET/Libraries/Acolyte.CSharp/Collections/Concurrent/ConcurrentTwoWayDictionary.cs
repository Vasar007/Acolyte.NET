using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;

namespace Acolyte.Collections.Concurrent
{
    /// <summary>
    /// Maintains forward and reverse indexes with a shared lock for writes.
    /// </summary>
    /// <remarks>
    /// Lookups do not take the write lock. Separate reads can observe different stages of the same update.
    /// </remarks>
    /// <typeparam name="TKey">The key type. Keys must be unique and non-null.</typeparam>
    /// <typeparam name="TValue">The value type. Values must be unique and non-null.</typeparam>
    public class ConcurrentTwoWayDictionary<TKey, TValue> : TwoWayDictionary<TKey, TValue>
        where TKey : notnull
        where TValue : notnull
    {
        private delegate void HandleKeyWithSameItemDelegate<T1, T2>(T1 newSource,
            TwoWayDictionaryAddFlags flags, T2 value);

        private readonly object _lock;

        /// <summary>
        /// Compares keys in the forward index.
        /// </summary>
        protected readonly IEqualityComparer<TKey> KeyComparer;
        /// <summary>
        /// Compares values in the reverse index.
        /// </summary>
        protected readonly IEqualityComparer<TValue> ValueComparer;
        /// <summary>
        /// Stores the value for each key. Keep the reverse index in sync with this index.
        /// </summary>
        protected readonly ConcurrentDictionary<TKey, TValue> FwdConcurrentDictionary;
        /// <summary>
        /// Stores the key for each value. Keep the forward index in sync with this index.
        /// </summary>
        protected readonly ConcurrentDictionary<TValue, TKey> RevConcurrentDictionary;

        /// <summary>
        /// Creates an empty dictionary with the default comparers.
        /// </summary>
        public ConcurrentTwoWayDictionary()
            : this(null, null)
        {
        }

        /// <summary>
        /// Creates an empty dictionary with a custom key comparer.
        /// </summary>
        /// <param name="keyComparer">The key comparer, or <see langword="null" /> for the default key comparer.</param>
        public ConcurrentTwoWayDictionary(
            IEqualityComparer<TKey>? keyComparer)
            : this(keyComparer, valueComparer: null)
        {
        }

        /// <summary>
        /// Creates an empty dictionary with a custom value comparer.
        /// </summary>
        /// <param name="valueComparer">The value comparer, or <see langword="null" /> for the default value comparer.</param>
        public ConcurrentTwoWayDictionary(
            IEqualityComparer<TValue>? valueComparer)
            : this(keyComparer: null, valueComparer)
        {
        }

        /// <summary>
        /// Creates an empty dictionary with independent comparers for keys and values.
        /// </summary>
        /// <param name="keyComparer">The key comparer, or <see langword="null" /> for the default key comparer.</param>
        /// <param name="valueComparer">The value comparer, or <see langword="null" /> for the default value comparer.</param>
        public ConcurrentTwoWayDictionary(
            IEqualityComparer<TKey>? keyComparer,
            IEqualityComparer<TValue>? valueComparer)
            : this(
                keyComparer ?? EqualityComparer<TKey>.Default,
                valueComparer ?? EqualityComparer<TValue>.Default,
                true)
        {
        }

        private ConcurrentTwoWayDictionary(
            IEqualityComparer<TKey> keyComparer,
            IEqualityComparer<TValue> valueComparer,
            bool _)
            : base(new ConcurrentDictionary<TKey, TValue>(keyComparer),
                   new ConcurrentDictionary<TValue, TKey>(valueComparer))
        {
            KeyComparer = keyComparer;
            ValueComparer = valueComparer;
            RevConcurrentDictionary = (ConcurrentDictionary<TValue, TKey>) RevDictionary;
            FwdConcurrentDictionary = (ConcurrentDictionary<TKey, TValue>) FwdDictionary;

            _lock = new object();
        }

        /// <summary>
        /// Gets the value for a key or asks a factory to supply one.
        /// </summary>
        /// <remarks>
        /// By default, competing callers can run their factories concurrently. The blocking option runs the factory under the write lock.
        /// </remarks>
        /// <param name="key">The key to look up.</param>
        /// <param name="valueFactory">The function that creates a value for a missing key.</param>
        /// <param name="flags">The options for factory execution and conflicts in the opposite index.</param>
        /// <returns>
        /// The existing or newly stored value. With <see cref="TwoWayDictionaryAddFlags.Safe" />,
        /// a conflict returns the factory result without adding the pair.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// The key is <see langword="null" /> or the dictionary attempts to store a <see langword="null" /> factory result.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// The generated value belongs to another key and the flags omit <see cref="TwoWayDictionaryAddFlags.Safe" />.
        /// </exception>
        /// <exception cref="NotSupportedException">
        /// The factory returns an <see cref="IDisposable" /> without <see cref="TwoWayDictionaryAddFlags.Blocking" />.
        /// </exception>
        public TValue GetOrAddValue(TKey key, Func<TKey, TValue> valueFactory,
            TwoWayDictionaryAddFlags flags)
        {
            return GetOrAdd(
                source: key,
                targetFactory: valueFactory,
                flags: flags,
                fwdConcurrentDictionary: FwdConcurrentDictionary,
                revConcurrentDictionary: RevConcurrentDictionary,
                errorHandler: HandleKeyWithSameValue
            );
        }

        /// <summary>
        /// Gets the key for a value or asks a factory to supply one.
        /// </summary>
        /// <remarks>
        /// By default, competing callers can run their factories concurrently. The blocking option runs the factory under the write lock.
        /// </remarks>
        /// <param name="value">The value to look up.</param>
        /// <param name="keyFactory">The function that creates a key for a missing value.</param>
        /// <param name="flags">The options for factory execution and conflicts in the opposite index.</param>
        /// <returns>
        /// The existing or newly stored key. With <see cref="TwoWayDictionaryAddFlags.Safe" />,
        /// a conflict returns the factory result without adding the pair.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// The value is <see langword="null" /> or the dictionary attempts to store a <see langword="null" /> factory result.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// The generated key belongs to another value and the flags omit <see cref="TwoWayDictionaryAddFlags.Safe" />.
        /// </exception>
        /// <exception cref="NotSupportedException">
        /// The factory returns an <see cref="IDisposable" /> without <see cref="TwoWayDictionaryAddFlags.Blocking" />.
        /// </exception>
        public TKey GetOrAddKey(TValue value, Func<TValue, TKey> keyFactory,
            TwoWayDictionaryAddFlags flags)
        {
            return GetOrAdd(
                source: value,
                targetFactory: keyFactory,
                flags: flags,
                fwdConcurrentDictionary: RevConcurrentDictionary,
                revConcurrentDictionary: FwdConcurrentDictionary,
                errorHandler: HandleValueWithSameKey
            );
        }

        private T2 GetOrAdd<T1, T2>(
            T1 source,
            Func<T1, T2> targetFactory,
            TwoWayDictionaryAddFlags flags,
            ConcurrentDictionary<T1, T2> fwdConcurrentDictionary,
            ConcurrentDictionary<T2, T1> revConcurrentDictionary,
            HandleKeyWithSameItemDelegate<T1, T2> errorHandler)
            where T1 : notnull
            where T2 : notnull
        {
            if (fwdConcurrentDictionary.TryGetValue(source, out T2? existing))
            {
                return existing;
            }

            if (flags.HasFlag(TwoWayDictionaryAddFlags.Blocking))
            {
                lock (_lock)
                {
                    if (fwdConcurrentDictionary.TryGetValue(source, out existing))
                    {
                        return existing;
                    }

                    return StoreOrGetExisting(targetFactory(source));
                }
            }

            T2 target = targetFactory(source);
            ThrowIfDisposable(target);
            lock (_lock)
            {
                return StoreOrGetExisting(target);
            }

            T2 StoreOrGetExisting(T2 newTarget)
            {
                // A competing writer or the factory itself can add the source.
                if (fwdConcurrentDictionary.TryGetValue(source, out T2? current))
                {
                    return current;
                }

                if (revConcurrentDictionary.ContainsKey(newTarget))
                {
                    errorHandler(source, flags, newTarget);
                    return newTarget;
                }

                AddPair(fwdConcurrentDictionary, revConcurrentDictionary, source, newTarget);
                return newTarget;
            }
        }

        private static void ThrowIfDisposable<T>(T target)
        {
            if (target is IDisposable)
            {
                throw new NotSupportedException(
                    "Use blocking ConcurrentTwoWayDictionary to store disposable items."
                );
            }
        }

        private static void AddPair<T1, T2>(
            IDictionary<T1, T2> forward,
            IDictionary<T2, T1> reverse,
            T1 source,
            T2 target)
        {
            forward.Add(source, target);
            try
            {
                reverse.Add(target, source);
            }
            catch
            {
                forward.Remove(source);
                throw;
            }
        }

        private void HandleKeyWithSameValue(TKey newKey, TwoWayDictionaryAddFlags flags,
            TValue value)
        {
            TKey existingKey = RevConcurrentDictionary[value];

            string message =
                TwoWayDictionaryExceptions.KeyWithSameValue(existingKey, newKey, value);
            if (flags.HasFlag(TwoWayDictionaryAddFlags.Safe))
            {
                Trace.TraceWarning(message);
            }
            else
            {
                throw new ArgumentException(message, nameof(value));
            }
        }

        private void HandleValueWithSameKey(TValue newValue, TwoWayDictionaryAddFlags flags,
            TKey key)
        {
            TValue existingValue = FwdConcurrentDictionary[key];

            string message =
                TwoWayDictionaryExceptions.ItemWithSameKey(existingValue, key, newValue);
            if (flags.HasFlag(TwoWayDictionaryAddFlags.Safe))
            {
                Trace.TraceWarning(message);
            }
            else
            {
                throw new ArgumentException(message, nameof(key));
            }
        }

        /// <summary>
        /// Adds a new pair under the write lock.
        /// </summary>
        /// <param name="key">The new key.</param>
        /// <param name="value">The new value.</param>
        /// <exception cref="ArgumentNullException">
        /// The key or the value for a new pair is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// The dictionary already contains this pair.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// The key or value belongs to a different pair.
        /// </exception>
        /// <exception cref="NotSupportedException">
        /// The new value implements <see cref="IDisposable" />.
        /// </exception>
        public override void Add(TKey key, TValue value)
        {
            lock (_lock)
            {
                if (FwdConcurrentDictionary.TryGetValue(key, out TValue? existingValue))
                {
                    if (ValueComparer.Equals(existingValue, value))
                    {
                        throw new ArgumentException(TwoWayDictionaryExceptions.PairAlreadyAdded(key, value));
                    }

                    throw new InvalidOperationException(
                        TwoWayDictionaryExceptions.ItemWithSameKey(existingValue, key, value)
                    );
                }

                if (RevConcurrentDictionary.TryGetValue(value, out TKey? existingKey))
                {
                    throw new InvalidOperationException(
                        TwoWayDictionaryExceptions.KeyWithSameValue(existingKey, key, value)
                    );
                }

                ThrowIfDisposable(value);
                AddPair(FwdDictionary, RevDictionary, key, value);
            }
        }

        /// <inheritdoc />
        public override void Clear()
        {
            lock (_lock)
            {
                base.Clear();
            }
        }

        /// <inheritdoc />
        public override void RemoveByKey(TKey key)
        {
            lock (_lock)
            {
                if (FwdConcurrentDictionary.TryRemove(key, out TValue? value))
                {
                    RevConcurrentDictionary.TryRemove(value, out _);
                }
            }
        }

        /// <inheritdoc />
        public override void RemoveByValue(TValue value)
        {
            lock (_lock)
            {
                if (RevConcurrentDictionary.TryRemove(value, out TKey? key))
                {
                    FwdConcurrentDictionary.TryRemove(key, out _);
                }
            }
        }
    }
}
