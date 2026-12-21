using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Acolyte.Assertions;
using Acolyte.Common;

namespace Acolyte.Collections.Concurrent
{
    /// <summary>
    /// Removes expired entries on the next access to the dictionary.
    /// Each scan compares creation times with the time at the start of the scan.
    /// </summary>
    /// <remarks>
    /// Every entry needs a creation time. The dictionary rejects null value arguments even on a hit.
    /// A factory that returns <see langword="null" /> causes an <see cref="InvalidOperationException" />.
    /// </remarks>
    /// <typeparam name="TKey">The type of the keys in the dictionary.</typeparam>
    /// <typeparam name="TValue">The type of the values in the dictionary.</typeparam>
    public class TimeBasedConcurrentDictionary<TKey, TValue> :
        ICollection<KeyValuePair<TKey, TValue>>,
        IEnumerable<KeyValuePair<TKey, TValue>>,
        IEnumerable,
        IDictionary<TKey, TValue>,
        IReadOnlyCollection<KeyValuePair<TKey, TValue>>,
        IReadOnlyDictionary<TKey, TValue>,
        IConcurrentDictionary<TKey, TValue>,
        ICollection,
        IDictionary
        where TKey : notnull
        where TValue : IHaveCreationTime
    {
        #region Private Fields

        private readonly TimeSpan _lifeTime;
        private readonly TimeProvider _timeProvider = TimeProvider.System;

        private readonly ConcurrentDictionary<TKey, TValue> _dictionary;

        // Equal values can have different creation times. Track changes across calls to the getter.
        private readonly object _mutationLock = new();
        private long _revision;

        #endregion

        #region Public Properties

        /// <summary>
        /// Gets or initializes the clock for expiry scans. Defaults to <see cref="TimeProvider.System" />.
        /// </summary>
        /// <exception cref="ArgumentNullException">The supplied clock is <see langword="null" />.</exception>
        public TimeProvider TimeProvider
        {
            get => _timeProvider;
            init => _timeProvider = value.ThrowIfNull();
        }

        /// <summary>
        /// Gets the maximum age of an entry. Reading this property also removes expired entries.
        /// </summary>
        public TimeSpan LifeTime
        {
            get
            {
                CleanupExpiredObjects();
                return _lifeTime;
            }
        }

        /// <summary>
        /// Removes expired entries before a read or a write. A write adds or replaces the value.
        /// </summary>
        /// <param name="key">The key to read or update.</param>
        /// <returns>The value for <paramref name="key" />.</returns>
        /// <exception cref="ArgumentNullException">
        /// The key or the assigned value is <see langword="null" />.
        /// </exception>
        /// <exception cref="KeyNotFoundException">
        /// A read found no entry for <paramref name="key" /> after cleanup.
        /// </exception>
        public TValue this[[DisallowNull] TKey key]
        {
            get
            {
                CleanupExpiredObjects();
                return _dictionary[key];
            }

            set
            {
                CleanupExpiredObjects();
                lock (_mutationLock)
                {
                    _dictionary[key] = value.ThrowIfNullValue();
                    ++_revision;
                }
            }
        }

        /// <summary>
        /// Gets a value that indicates whether the dictionary is empty after an expiration scan.
        /// </summary>
        public bool IsEmpty
        {
            get
            {
                CleanupExpiredObjects();
                return _dictionary.IsEmpty;
            }
        }

        /// <summary>
        /// Gets the number of entries after an expiration scan.
        /// </summary>
        public int Count
        {
            get
            {
                CleanupExpiredObjects();
                return _dictionary.Count;
            }
        }

        /// <summary>
        /// Gets a snapshot of the keys after an expiration scan.
        /// </summary>
        public ICollection<TKey> Keys
        {
            get
            {
                CleanupExpiredObjects();
                return _dictionary.Keys;
            }
        }

        /// <summary>
        /// Gets a snapshot of the values after an expiration scan.
        /// </summary>
        public ICollection<TValue> Values
        {
            get
            {
                CleanupExpiredObjects();
                return _dictionary.Values;
            }
        }

        #endregion

        #region Explicit Properties

        bool ICollection<KeyValuePair<TKey, TValue>>.IsReadOnly =>
            ((ICollection<KeyValuePair<TKey, TValue>>) _dictionary).IsReadOnly;

        bool IDictionary.IsReadOnly => ((IDictionary) _dictionary).IsReadOnly;

        IEnumerable<TKey> IReadOnlyDictionary<TKey, TValue>.Keys => Keys;

        IEnumerable<TValue> IReadOnlyDictionary<TKey, TValue>.Values => Values;

        bool ICollection.IsSynchronized => ((ICollection) _dictionary).IsSynchronized;

        object ICollection.SyncRoot => ((ICollection) _dictionary).SyncRoot;

        bool IDictionary.IsFixedSize => ((IDictionary) _dictionary).IsFixedSize;

        ICollection IDictionary.Keys
        {
            get
            {
                CleanupExpiredObjects();
                return ((IDictionary) _dictionary).Keys;
            }
        }

        ICollection IDictionary.Values
        {
            get
            {
                CleanupExpiredObjects();
                return ((IDictionary) _dictionary).Values;
            }
        }

        object? IDictionary.this[[DisallowNull] object key]
        {
            get
            {
                CleanupExpiredObjects();
                return ((IDictionary) _dictionary)[key];
            }

            set
            {
                CleanupExpiredObjects();
                lock (_mutationLock)
                {
                    ((IDictionary) _dictionary)[key] = value.ThrowIfNull();
                    ++_revision;
                }
            }
        }
        #endregion


        #region Constructors

        /// <inheritdoc cref="ConcurrentDictionary{TKey, TValue}.ConcurrentDictionary()" />
        /// <param name="lifeTime">
        /// The specified life time of the objects stored in dictionary.
        /// </param>
        public TimeBasedConcurrentDictionary(
            TimeSpan lifeTime)
        {
            _lifeTime = lifeTime;
            _dictionary = new ConcurrentDictionary<TKey, TValue>();
        }

        /// <inheritdoc cref="ConcurrentDictionary{TKey, TValue}.ConcurrentDictionary(IEnumerable{KeyValuePair{TKey, TValue}})" />
        /// <inheritdoc cref="TimeBasedConcurrentDictionary{TKey, TValue}.TimeBasedConcurrentDictionary(TimeSpan)" path="//param" />
        public TimeBasedConcurrentDictionary(
            TimeSpan lifeTime,
            IEnumerable<KeyValuePair<TKey, TValue>> collection)
        {
            collection.ThrowIfNull();

            _lifeTime = lifeTime;
            _dictionary = CopyEntries(collection);
        }

        /// <inheritdoc cref="ConcurrentDictionary{TKey, TValue}.ConcurrentDictionary(IEqualityComparer{TKey})" />
        /// <inheritdoc cref="TimeBasedConcurrentDictionary{TKey, TValue}.TimeBasedConcurrentDictionary(TimeSpan)" path="//param" />
        public TimeBasedConcurrentDictionary(
            TimeSpan lifeTime,
            IEqualityComparer<TKey> comparer)
        {
            comparer.ThrowIfNull();

            _lifeTime = lifeTime;
            _dictionary = new ConcurrentDictionary<TKey, TValue>(comparer);
        }

        /// <inheritdoc cref="ConcurrentDictionary{TKey, TValue}.ConcurrentDictionary(IEnumerable{KeyValuePair{TKey, TValue}}, IEqualityComparer{TKey})" />
        /// <inheritdoc cref="TimeBasedConcurrentDictionary{TKey, TValue}.TimeBasedConcurrentDictionary(TimeSpan)" path="//param" />
        public TimeBasedConcurrentDictionary(
            TimeSpan lifeTime,
            IEnumerable<KeyValuePair<TKey, TValue>> collection,
            IEqualityComparer<TKey> comparer)
        {
            collection.ThrowIfNull();
            comparer.ThrowIfNull();

            _lifeTime = lifeTime;
            _dictionary = CopyEntries(collection, comparer);
        }

        /// <inheritdoc cref="ConcurrentDictionary{TKey, TValue}.ConcurrentDictionary(int, int)" />
        /// <inheritdoc cref="TimeBasedConcurrentDictionary{TKey, TValue}.TimeBasedConcurrentDictionary(TimeSpan)" path="//param" />
        public TimeBasedConcurrentDictionary(
            TimeSpan lifeTime,
            int concurrencyLevel,
            int capacity)
        {
            concurrencyLevel.ThrowIfValueIsOutOfRange(1, int.MaxValue);
            capacity.ThrowIfValueIsOutOfRange(0, int.MaxValue);

            _lifeTime = lifeTime;
            _dictionary = new ConcurrentDictionary<TKey, TValue>(concurrencyLevel, capacity);
        }

        /// <inheritdoc cref="ConcurrentDictionary{TKey, TValue}.ConcurrentDictionary(int, IEnumerable{KeyValuePair{TKey, TValue}}, IEqualityComparer{TKey})" />
        /// <inheritdoc cref="TimeBasedConcurrentDictionary{TKey, TValue}.TimeBasedConcurrentDictionary(TimeSpan)" path="//param" />
        public TimeBasedConcurrentDictionary(
            TimeSpan lifeTime,
            int concurrencyLevel,
            IEnumerable<KeyValuePair<TKey, TValue>> collection,
            IEqualityComparer<TKey> comparer)
        {
            concurrencyLevel.ThrowIfValueIsOutOfRange(1, int.MaxValue);
            collection.ThrowIfNull();
            comparer.ThrowIfNull();

            _lifeTime = lifeTime;
            _dictionary = CopyEntries(collection, comparer, concurrencyLevel);
        }

        /// <inheritdoc cref="ConcurrentDictionary{TKey, TValue}.ConcurrentDictionary(int, int, IEqualityComparer{TKey})" />
        /// <inheritdoc cref="TimeBasedConcurrentDictionary{TKey, TValue}.TimeBasedConcurrentDictionary(TimeSpan)" path="//param" />
        public TimeBasedConcurrentDictionary(
            TimeSpan lifeTime,
            int concurrencyLevel,
            int capacity,
            IEqualityComparer<TKey> comparer)
        {
            concurrencyLevel.ThrowIfValueIsOutOfRange(1, int.MaxValue);
            capacity.ThrowIfValueIsOutOfRange(0, int.MaxValue);
            comparer.ThrowIfNull();

            _lifeTime = lifeTime;
            _dictionary = new ConcurrentDictionary<TKey, TValue>(concurrencyLevel, capacity, comparer);
        }

        #endregion

        private static ConcurrentDictionary<TKey, TValue> CopyEntries(
            IEnumerable<KeyValuePair<TKey, TValue>> collection,
            IEqualityComparer<TKey>? comparer = null,
            int? concurrencyLevel = null)
        {
            // A subclass can supply its own enumerator.
            if (default(TValue) is null && collection.GetType() == typeof(Dictionary<TKey, TValue>))
            {
                collection = new CheckedEntries((Dictionary<TKey, TValue>) collection);
            }

            var copy = concurrencyLevel.HasValue
                ? new ConcurrentDictionary<TKey, TValue>(concurrencyLevel.Value, collection, comparer)
                : new ConcurrentDictionary<TKey, TValue>(collection, comparer);

            if (default(TValue) is null)
            {
                bool hasNull = collection is CheckedEntries entries ? entries.HasNull : ContainsNull(copy);
                ThrowsExtensions.ThrowIfEntryHasNullValue(hasNull, nameof(collection));
            }

            return copy;
        }

        private static bool ContainsNull(ConcurrentDictionary<TKey, TValue> entries)
        {
            foreach (var entry in entries)
            {
                if (entry.Value is null) return true;
            }

            return false;
        }

        // Only the ConcurrentDictionary constructor enumerates this private view.
        private sealed class CheckedEntries :
            IReadOnlyCollection<KeyValuePair<TKey, TValue>>, IEnumerator<KeyValuePair<TKey, TValue>>
        {
            private readonly Dictionary<TKey, TValue> _source;
            private Dictionary<TKey, TValue>.Enumerator _iterator;

            public CheckedEntries(Dictionary<TKey, TValue> source)
            {
                _source = source;
            }

            public bool HasNull { get; private set; }
            public int Count => _source.Count;
            public KeyValuePair<TKey, TValue> Current => _iterator.Current;
            object IEnumerator.Current => Current;

            public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
            {
                _iterator = _source.GetEnumerator();
                return this;
            }

            IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

            public bool MoveNext()
            {
                if (!_iterator.MoveNext()) return false;

                // Defer rejection until the copy succeeds so duplicate keys still take precedence.
                if (_iterator.Current.Value is null) HasNull = true;
                return true;
            }

            public void Dispose() => _iterator.Dispose();
            public void Reset() => throw new NotSupportedException();
        }

        private static TValue RequireFactoryResult(TValue value)
        {
            return value is null
                ? throw new InvalidOperationException("The entry factory returned null.")
                : value;
        }

        #region IConcurrentDictionary<TKey, TValue> Implementation

        /// <inheritdoc />
        public TValue AddOrUpdate([DisallowNull] TKey key, TValue addValue,
            Func<TKey, TValue, TValue> updateValueFactory)
        {
            return AddOrUpdateCore(key, addValue.ThrowIfNullValue(), null, updateValueFactory);
        }

        /// <inheritdoc />
        public TValue AddOrUpdate([DisallowNull] TKey key, Func<TKey, TValue> addValueFactory,
            Func<TKey, TValue, TValue> updateValueFactory)
        {
            addValueFactory.ThrowIfNull();
            return AddOrUpdateCore(key, default!, addValueFactory, updateValueFactory);
        }

        private TValue AddOrUpdateCore(TKey key, TValue addValue,
            Func<TKey, TValue>? addValueFactory, Func<TKey, TValue, TValue> updateValueFactory)
        {
            CleanupExpiredObjects();
            key.ThrowIfNullValue();
            updateValueFactory.ThrowIfNull();

            return ApplyUpdate(
                key,
                static (k, state) => state.Add is null ? state.Value : state.Add(k),
                static (k, current, state) => state.Update(k, current),
                new UpdateState(addValue, addValueFactory, updateValueFactory)
            );
        }

        private readonly record struct UpdateState(
            TValue Value,
            Func<TKey, TValue>? Add,
            Func<TKey, TValue, TValue> Update);

        private TValue ApplyUpdate<TArg>(TKey key, Func<TKey, TArg, TValue> addValueFactory,
            Func<TKey, TValue, TArg, TValue> updateValueFactory, TArg factoryArgument)
        {
            // Factories can block or call back into this dictionary. Run them outside the lock.
            while (true)
            {
                if (_dictionary.TryGetValue(key, out var current))
                {
                    TValue updated = RequireFactoryResult(updateValueFactory(key, current, factoryArgument));
                    if (TryUpdateCore(key, updated, current, fromFactory: true)) return updated;
                }
                else
                {
                    TValue added = RequireFactoryResult(addValueFactory(key, factoryArgument));
                    if (_dictionary.TryAdd(key, added)) return added;
                }
            }
        }

        /// <inheritdoc />
        public TValue AddOrUpdate<TArg>([DisallowNull] TKey key,
            Func<TKey, TArg, TValue> addValueFactory,
            Func<TKey, TValue, TArg, TValue> updateValueFactory, TArg factoryArgument)
        {
            addValueFactory.ThrowIfNull();
            updateValueFactory.ThrowIfNull();
            CleanupExpiredObjects();
            key.ThrowIfNullValue();
            return ApplyUpdate(key, addValueFactory, updateValueFactory, factoryArgument);
        }

        /// <inheritdoc />
        public TValue GetOrAdd([DisallowNull] TKey key, TValue value)
        {
            CleanupExpiredObjects();
            return _dictionary.GetOrAdd(key, value.ThrowIfNullValue());
        }

        /// <inheritdoc />
        public TValue GetOrAdd([DisallowNull] TKey key, Func<TKey, TValue> valueFactory)
        {
            CleanupExpiredObjects();
            valueFactory.ThrowIfNull();
            return _dictionary.GetOrAdd(key, static (k, factory) => RequireFactoryResult(factory(k)), valueFactory);
        }

        /// <inheritdoc />
        public TValue GetOrAdd<TArg>([DisallowNull] TKey key, Func<TKey, TArg, TValue> valueFactory,
            TArg factoryArgument)
        {
            CleanupExpiredObjects();
            valueFactory.ThrowIfNull();
            return _dictionary.GetOrAdd(
                key,
                static (k, state) => RequireFactoryResult(state.Factory(k, state.Argument)),
                new FactoryState<TArg>(valueFactory, factoryArgument)
            );
        }

        private readonly record struct FactoryState<TArg>(Func<TKey, TArg, TValue> Factory, TArg Argument);

        /// <inheritdoc />
        public bool TryAdd([DisallowNull] TKey key, TValue value)
        {
            CleanupExpiredObjects();
            return _dictionary.TryAdd(key, value.ThrowIfNullValue());
        }

        /// <inheritdoc />
        public bool TryRemove([DisallowNull] TKey key, [MaybeNullWhen(false)] out TValue value)
        {
            CleanupExpiredObjects();
            lock (_mutationLock)
            {
                if (!_dictionary.TryRemove(key, out value)) return false;
                ++_revision;
                return true;
            }
        }

        /// <inheritdoc />
        public bool TryUpdate([DisallowNull] TKey key, TValue newValue, TValue comparisonValue)
        {
            CleanupExpiredObjects();
            return TryUpdateCore(key, newValue.ThrowIfNullValue(), comparisonValue, fromFactory: false);
        }

        private bool TryUpdateCore(TKey key, TValue newValue, TValue comparisonValue, bool fromFactory)
        {
            lock (_mutationLock)
            {
                // A factory must not overwrite a new instance that compares equal to the old one.
                if (fromFactory && !typeof(TValue).IsValueType &&
                    (!_dictionary.TryGetValue(key, out var current) || !ReferenceEquals(current, comparisonValue)))
                {
                    return false;
                }

                if (!_dictionary.TryUpdate(key, newValue, comparisonValue)) return false;
                ++_revision;
                return true;
            }
        }

        #endregion

        #region ICollection<KeyValuePair<TKey, TValue>> Implementation

        /// <summary>
        /// Removes all entries without inspecting their creation times.
        /// </summary>
        public void Clear()
        {
            lock (_mutationLock)
            {
                _dictionary.Clear();
                ++_revision;
            }
        }

        void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> item)
        {
            CleanupExpiredObjects();
            ThrowsExtensions.ThrowIfEntryHasNullValue(item.Value is null, nameof(item));
            ((ICollection<KeyValuePair<TKey, TValue>>) _dictionary).Add(item);
        }

        bool ICollection<KeyValuePair<TKey, TValue>>.Contains(KeyValuePair<TKey, TValue> item)
        {
            CleanupExpiredObjects();
            return ((ICollection<KeyValuePair<TKey, TValue>>) _dictionary).Contains(item);
        }

        void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array,
            int arrayIndex)
        {
            CleanupExpiredObjects();
            ((ICollection<KeyValuePair<TKey, TValue>>) _dictionary).CopyTo(array, arrayIndex);
        }

        bool ICollection<KeyValuePair<TKey, TValue>>.Remove(KeyValuePair<TKey, TValue> item)
        {
            CleanupExpiredObjects();
            lock (_mutationLock)
            {
                if (!((ICollection<KeyValuePair<TKey, TValue>>) _dictionary).Remove(item)) return false;
                ++_revision;
                return true;
            }
        }

        #endregion

        #region ICollection Implementation

        void ICollection.CopyTo(Array array, int index)
        {
            CleanupExpiredObjects();
            ((ICollection) _dictionary).CopyTo(array, index);
        }

        #endregion

        #region IDictionary<TKey, TValue> Implementation

        /// <inheritdoc />
        public bool ContainsKey([DisallowNull] TKey key)
        {
            CleanupExpiredObjects();
            return _dictionary.ContainsKey(key);
        }

        /// <inheritdoc />
        public bool TryGetValue([DisallowNull] TKey key, [MaybeNullWhen(false)] out TValue value)
        {
            CleanupExpiredObjects();
            return _dictionary.TryGetValue(key, out value);
        }

        /// <inheritdoc />
        void IDictionary<TKey, TValue>.Add([DisallowNull] TKey key, TValue value)
        {
            CleanupExpiredObjects();
            ((IDictionary<TKey, TValue>) _dictionary).Add(key, value.ThrowIfNullValue());
        }

        /// <inheritdoc />
        bool IDictionary<TKey, TValue>.Remove([DisallowNull] TKey key)
        {
            return TryRemove(key, out _);
        }

        #endregion

        #region IDictionary Implementation

        /// <inheritdoc />
        void IDictionary.Add([DisallowNull] object key, object? value)
        {
            CleanupExpiredObjects();
            ((IDictionary) _dictionary).Add(key, value.ThrowIfNull());
        }

        /// <inheritdoc />
        bool IDictionary.Contains([DisallowNull] object key)
        {
            CleanupExpiredObjects();
            return ((IDictionary) _dictionary).Contains(key);
        }

        /// <inheritdoc />
        IDictionaryEnumerator IDictionary.GetEnumerator()
        {
            CleanupExpiredObjects();
            return ((IDictionary) _dictionary).GetEnumerator();
        }

        /// <inheritdoc />
        void IDictionary.Remove([DisallowNull] object key)
        {
            CleanupExpiredObjects();
            lock (_mutationLock)
            {
                ((IDictionary) _dictionary).Remove(key);
                ++_revision;
            }
        }

        #endregion

        #region IEnumerable<KeyValuePair<TKey, TValue>> Implementation

        /// <inheritdoc />
        public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
        {
            CleanupExpiredObjects();
            return _dictionary.GetEnumerator();
        }

        #endregion

        #region IEnumerable Implementation

        /// <inheritdoc />
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        #endregion

        #region Protected Implementation Details

        /// <summary>
        /// Removes entries whose age exceeds <see cref="LifeTime" /> at the start of this scan.
        /// </summary>
        /// <remarks>
        /// Before removal, the scan tests the current value again against the same UTC time.
        /// A replacement within the lifetime survives the scan.
        /// </remarks>
        protected void CleanupExpiredObjects()
        {
            DateTime now = _timeProvider.GetUtcNow().UtcDateTime;
            foreach (var kvp in _dictionary)
            {
                if (now - kvp.Value.CreationTimeUtc > _lifeTime)
                {
                    RemoveIfExpired(kvp.Key, now);
                }
            }
        }

        private void RemoveIfExpired(TKey key, DateTime now)
        {
            while (true)
            {
                long revision;
                TValue current;
                lock (_mutationLock)
                {
                    if (!_dictionary.TryGetValue(key, out current!)) return;
                    revision = _revision;
                }

                if (now - current.CreationTimeUtc <= _lifeTime) return;

                lock (_mutationLock)
                {
                    if (_revision != revision) continue;
                    _dictionary.TryRemove(key, out _);
                    ++_revision;
                    return;
                }
            }
        }

        #endregion
    }
}
