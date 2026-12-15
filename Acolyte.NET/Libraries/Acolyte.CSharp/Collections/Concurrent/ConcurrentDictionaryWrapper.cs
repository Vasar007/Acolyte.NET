using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace Acolyte.Collections.Concurrent
{
    /// <summary>
    /// Exposes <see cref="ConcurrentDictionary{TKey, TValue}" /> through <see cref="IConcurrentDictionary{TKey, TValue}" />.
    /// </summary>
    /// <typeparam name="TKey">The type of the keys.</typeparam>
    /// <typeparam name="TValue">The type of the values.</typeparam>
    public class ConcurrentDictionaryWrapper<TKey, TValue> :
        ConcurrentDictionary<TKey, TValue>,
        IConcurrentDictionary<TKey, TValue>
        where TKey : notnull
    {
        #region Constructors

        /// <inheritdoc cref="ConcurrentDictionary{TKey, TValue}.ConcurrentDictionary()" />
        public ConcurrentDictionaryWrapper()
            : base()
        {
        }

        /// <inheritdoc cref="ConcurrentDictionary{TKey, TValue}.ConcurrentDictionary(IEnumerable{KeyValuePair{TKey, TValue}})" />
        public ConcurrentDictionaryWrapper(
            IEnumerable<KeyValuePair<TKey, TValue>> collection)
            : base(collection)
        {
        }

        /// <inheritdoc cref="ConcurrentDictionary{TKey, TValue}.ConcurrentDictionary(IEqualityComparer{TKey})" />
        public ConcurrentDictionaryWrapper(
            IEqualityComparer<TKey> comparer)
            : base(comparer)
        {
        }

        /// <inheritdoc cref="ConcurrentDictionary{TKey, TValue}.ConcurrentDictionary(IEnumerable{KeyValuePair{TKey, TValue}}, IEqualityComparer{TKey})" />
        public ConcurrentDictionaryWrapper(
            IEnumerable<KeyValuePair<TKey, TValue>> collection,
            IEqualityComparer<TKey> comparer)
            : base(collection, comparer)
        {
        }

        /// <inheritdoc cref="ConcurrentDictionary{TKey, TValue}.ConcurrentDictionary(int, int)" />
        public ConcurrentDictionaryWrapper(
            int concurrencyLevel,
            int capacity)
            : base(concurrencyLevel, capacity)
        {
        }

        /// <inheritdoc cref="ConcurrentDictionary{TKey, TValue}.ConcurrentDictionary(int, IEnumerable{KeyValuePair{TKey, TValue}}, IEqualityComparer{TKey})" />
        public ConcurrentDictionaryWrapper(
            int concurrencyLevel,
            IEnumerable<KeyValuePair<TKey, TValue>> collection,
            IEqualityComparer<TKey> comparer)
            : base(concurrencyLevel, collection, comparer)
        {
        }

        /// <inheritdoc cref="ConcurrentDictionary{TKey, TValue}.ConcurrentDictionary(int, int, IEqualityComparer{TKey})" />
        public ConcurrentDictionaryWrapper(
            int concurrencyLevel,
            int capacity,
            IEqualityComparer<TKey> comparer)
            : base(concurrencyLevel, capacity, comparer)
        {
        }

        #endregion

        TValue IConcurrentDictionary<TKey, TValue>.AddOrUpdate<TArg>(
            TKey key,
            Func<TKey, TArg, TValue> addValueFactory,
            Func<TKey, TValue, TArg, TValue> updateValueFactory,
            TArg factoryArgument)
        {
            return AddOrUpdate(key, addValueFactory, updateValueFactory, factoryArgument);
        }

        TValue IConcurrentDictionary<TKey, TValue>.GetOrAdd<TArg>(
            TKey key,
            Func<TKey, TArg, TValue> valueFactory,
            TArg factoryArgument)
        {
            return GetOrAdd(key, valueFactory, factoryArgument);
        }
    }
}
