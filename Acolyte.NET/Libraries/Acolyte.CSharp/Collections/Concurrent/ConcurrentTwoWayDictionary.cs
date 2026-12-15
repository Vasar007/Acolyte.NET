using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;

namespace Acolyte.Collections.Concurrent
{
    public class ConcurrentTwoWayDictionary<TKey, TValue> : TwoWayDictionary<TKey, TValue>
    {
        private delegate void HandleKeyWithSameItemDelegate<T1, T2>(T1 newSource,
            TwoWayDictionaryAddFlags flags, T2 value);

        private readonly object _lock;

        protected readonly IEqualityComparer<TKey> KeyComparer;
        protected readonly IEqualityComparer<TValue> ValueComparer;
        protected readonly ConcurrentDictionary<TKey, TValue> FwdConcurrentDictionary;
        protected readonly ConcurrentDictionary<TValue, TKey> RevConcurrentDictionary;

        public ConcurrentTwoWayDictionary()
            : this(null, null)
        {
        }

        public ConcurrentTwoWayDictionary(
            IEqualityComparer<TKey>? keyComparer)
            : this(keyComparer, valueComparer: null)
        {
        }

        public ConcurrentTwoWayDictionary(
            IEqualityComparer<TValue>? valueComparer)
            : this(keyComparer: null, valueComparer)
        {
        }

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
        {
            if (fwdConcurrentDictionary.TryGetValue(source, out T2 existing))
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
                if (fwdConcurrentDictionary.TryGetValue(source, out T2 current))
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

        public override void Add(TKey key, TValue value)
        {
            lock (_lock)
            {
                if (FwdConcurrentDictionary.TryGetValue(key, out TValue existingValue))
                {
                    if (ValueComparer.Equals(existingValue, value))
                    {
                        throw new ArgumentException(TwoWayDictionaryExceptions.PairAlreadyAdded(key, value));
                    }

                    throw new InvalidOperationException(
                        TwoWayDictionaryExceptions.ItemWithSameKey(existingValue, key, value)
                    );
                }

                if (RevConcurrentDictionary.TryGetValue(value, out TKey existingKey))
                {
                    throw new InvalidOperationException(
                        TwoWayDictionaryExceptions.KeyWithSameValue(existingKey, key, value)
                    );
                }

                ThrowIfDisposable(value);
                AddPair(FwdDictionary, RevDictionary, key, value);
            }
        }

        public override void Clear()
        {
            lock (_lock)
            {
                base.Clear();
            }
        }

        public override void RemoveByKey(TKey key)
        {
            lock (_lock)
            {
                if (FwdConcurrentDictionary.TryRemove(key, out TValue value))
                {
                    RevConcurrentDictionary.TryRemove(value, out _);
                }
            }
        }

        public override void RemoveByValue(TValue value)
        {
            lock (_lock)
            {
                if (RevConcurrentDictionary.TryRemove(value, out TKey key))
                {
                    FwdConcurrentDictionary.TryRemove(key, out _);
                }
            }
        }
    }
}
