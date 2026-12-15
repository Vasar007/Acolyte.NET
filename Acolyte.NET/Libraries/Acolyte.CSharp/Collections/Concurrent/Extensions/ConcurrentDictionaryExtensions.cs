using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Acolyte.Assertions;
using Acolyte.Basic.Disposal;

namespace Acolyte.Collections.Concurrent
{
    /// <summary>
    /// Provides lookup, insertion, enumeration and disposal operations for concurrent dictionaries.
    /// </summary>
    public static class ConcurrentDictionaryExtensions
    {
        /// <summary>
        /// Looks up a reference by key.
        /// </summary>
        /// <typeparam name="TKey">The type of the keys.</typeparam>
        /// <typeparam name="TValue">The type of the values.</typeparam>
        /// <param name="dictionary">The dictionary to search.</param>
        /// <param name="key">The key to look up.</param>
        /// <returns>The stored reference, or <see langword="null" /> if the key is absent or its value is <see langword="null" />.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="dictionary" /> or <paramref name="key" /> is <see langword="null" />.
        /// </exception>
        public static TValue? TryGet<TKey, TValue>(
            this ConcurrentDictionary<TKey, TValue> dictionary, TKey key)
            where TKey : notnull
            where TValue : class?
        {
            dictionary.ThrowIfNull(nameof(dictionary));

            return dictionary.TryGetValue(key, out TValue? value)
                ? value
                : null;
        }

        /// <summary>
        /// Adds a pair if the key is absent.
        /// </summary>
        /// <typeparam name="TKey">The type of the keys.</typeparam>
        /// <typeparam name="TValue">The type of the values.</typeparam>
        /// <param name="dictionary">The dictionary to update.</param>
        /// <param name="pair">The key and value to insert.</param>
        /// <returns><see langword="true" /> if the call inserted the pair.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="dictionary" /> or the key in <paramref name="pair" /> is <see langword="null" />.
        /// </exception>
        public static bool TryAdd<TKey, TValue>(this ConcurrentDictionary<TKey, TValue> dictionary,
            KeyValuePair<TKey, TValue> pair)
            where TKey : notnull
        {
            dictionary.ThrowIfNull(nameof(dictionary));

            return dictionary.TryAdd(pair.Key, pair.Value);
        }

        /// <summary>
        /// Removes the entry with the supplied key, regardless of its current value.
        /// </summary>
        /// <typeparam name="TKey">The type of the keys.</typeparam>
        /// <typeparam name="TValue">The type of the values.</typeparam>
        /// <param name="dictionary">The dictionary to update.</param>
        /// <param name="pair">The pair that supplies the key. The method ignores its value.</param>
        /// <param name="value">The removed value, or the default value of <typeparamref name="TValue" /> if the key was absent.</param>
        /// <returns><see langword="true" /> if the call removed an entry.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="dictionary" /> or the key in <paramref name="pair" /> is <see langword="null" />.
        /// </exception>
        public static bool TryRemove<TKey, TValue>(
            this ConcurrentDictionary<TKey, TValue> dictionary, KeyValuePair<TKey, TValue> pair,
            [MaybeNullWhen(false)] out TValue value)
            where TKey : notnull
        {
            dictionary.ThrowIfNull(nameof(dictionary));

            return dictionary.TryRemove(pair.Key, out value);
        }

        /// <summary>
        /// Attempts to remove each key and dispose the value seen during enumeration.
        /// </summary>
        /// <remarks>
        /// Stop concurrent writes first. A replacement can be removed while the method disposes the earlier value.
        /// A disposal failure does not interrupt the loop.
        /// </remarks>
        /// <typeparam name="TKey">The type of the keys.</typeparam>
        /// <typeparam name="TValue">The type of the values.</typeparam>
        /// <param name="dictionary">The dictionary to empty. If it is <see langword="null" />, this method does nothing.</param>
        public static void DisposeAndClearSafe<TKey, TValue>(
            this ConcurrentDictionary<TKey, TValue>? dictionary)
            where TKey : notnull
            where TValue : IDisposable
        {
            if (dictionary is null) return;

            foreach (KeyValuePair<TKey, TValue> pair in dictionary)
            {
                dictionary.TryRemove(pair, out _);
                pair.Value.DisposeSafe();
            }
        }

        /// <summary>
        /// Gets or adds a value and compares the returned reference with the local factory result.
        /// </summary>
        /// <remarks>
        /// An existing <see langword="null" /> value or a shared factory result can produce <see langword="true" /> without an insertion.
        /// Concurrent callers can run their factories for the same key.
        /// </remarks>
        /// <typeparam name="TKey">The type of the keys.</typeparam>
        /// <typeparam name="TValue">The type of the values.</typeparam>
        /// <param name="dictionary">The dictionary to update.</param>
        /// <param name="key">The key to look up.</param>
        /// <param name="addValueFactory">The function that can supply a value for a missing key.</param>
        /// <param name="value">The reference that the dictionary returned for the key.</param>
        /// <returns><see langword="true" /> if the references are identical, including when both are <see langword="null" />.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="dictionary" />, <paramref name="key" /> or <paramref name="addValueFactory" /> is <see langword="null" />.
        /// </exception>
        public static bool IsAddedNotGotten<TKey, TValue>(
            this ConcurrentDictionary<TKey, TValue> dictionary,
            TKey key,
            Func<TKey, TValue?> addValueFactory,
            [MaybeNullWhen(false)] out TValue value)
            where TKey : notnull
            where TValue : class?
        {
            return dictionary.IsAddedNotGotten(
                key: key,
                addValueFactory: addValueFactory,
                allowNullValues: true,
                value: out value
            );
        }

        /// <summary>
        /// Gets or adds a value and compares the returned reference with the local factory result.
        /// </summary>
        /// <remarks>
        /// An existing <see langword="null" /> value or a shared factory result can produce <see langword="true" /> without an insertion.
        /// Concurrent callers can run their factories for the same key.
        /// </remarks>
        /// <typeparam name="TKey">The type of the keys.</typeparam>
        /// <typeparam name="TValue">The type of the values.</typeparam>
        /// <param name="dictionary">The dictionary to update.</param>
        /// <param name="key">The key to look up.</param>
        /// <param name="addValueFactory">The function that can supply a value for a missing key.</param>
        /// <param name="allowNullValues">Whether the factory can return <see langword="null" />. This option does not filter existing values.</param>
        /// <param name="value">The reference that the dictionary returned for the key.</param>
        /// <returns><see langword="true" /> if the references are identical, including when both are <see langword="null" />.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="dictionary" />, <paramref name="key" /> or <paramref name="addValueFactory" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="NotSupportedException">
        /// The factory returned <see langword="null" /> and <paramref name="allowNullValues" /> is <see langword="false" />.
        /// </exception>
        public static bool IsAddedNotGotten<TKey, TValue>(
            this ConcurrentDictionary<TKey, TValue> dictionary,
            TKey key,
            Func<TKey, TValue?> addValueFactory,
            bool allowNullValues,
            [MaybeNullWhen(false)] out TValue value)
            where TKey : notnull
            where TValue : class?
        {
            dictionary.ThrowIfNull(nameof(dictionary));
            addValueFactory.ThrowIfNull(nameof(addValueFactory));

            TValue? createdValue = default;
            Func<TKey, TValue?> valueFactory = k =>
            {
                createdValue = addValueFactory(key);
                if (createdValue is null && !allowNullValues)
                {
                    throw new NotSupportedException($"A new value cannot be null. Key: {key}");
                }

                return createdValue;
            };

            // ConcurrentDictionary allows to add null values.
            value = dictionary.GetOrAdd(key, valueFactory!);

            return ReferenceEquals(value, createdValue);
        }

        /// <summary>
        /// Enumerates the keys without copying the dictionary.
        /// </summary>
        /// <typeparam name="TKey">The type of the keys.</typeparam>
        /// <typeparam name="TValue">The type of the values.</typeparam>
        /// <param name="dictionary">The dictionary to search.</param>
        /// <returns>A deferred sequence of keys that can reflect concurrent changes.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="dictionary" /> is <see langword="null" />.
        /// </exception>
        public static IEnumerable<TKey> EnumerateKeys<TKey, TValue>(
            this ConcurrentDictionary<TKey, TValue> dictionary)
            where TKey : notnull
        {
            return dictionary.Select(kvp => kvp.Key);
        }

        /// <summary>
        /// Enumerates the values without copying the dictionary.
        /// </summary>
        /// <typeparam name="TKey">The type of the keys.</typeparam>
        /// <typeparam name="TValue">The type of the values.</typeparam>
        /// <param name="dictionary">The dictionary to search.</param>
        /// <returns>A deferred sequence of values that can reflect concurrent changes.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="dictionary" /> is <see langword="null" />.
        /// </exception>
        public static IEnumerable<TValue> EnumerateValues<TKey, TValue>(
            this ConcurrentDictionary<TKey, TValue> dictionary)
            where TKey : notnull
        {
            return dictionary.Select(kvp => kvp.Value);
        }

        /// <summary>
        /// Gets the current value or supplies a candidate for a missing key.
        /// </summary>
        /// <remarks>
        /// Concurrent calls can run the factory for the same key. Only one result can win the insertion.
        /// </remarks>
        /// <typeparam name="TKey">The type of the keys.</typeparam>
        /// <typeparam name="TArg">The type of the factory argument.</typeparam>
        /// <typeparam name="TValue">The type of the values.</typeparam>
        /// <param name="dictionary">The dictionary to update.</param>
        /// <param name="key">The key to look up.</param>
        /// <param name="arg">The argument to pass after the key.</param>
        /// <param name="valueFactory">The function that creates a value from the key and the supplied arguments.</param>
        /// <returns>The value this call added or the value another caller stored.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="dictionary" /> or <paramref name="key" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="NullReferenceException">
        /// The key is absent and the method calls a <see langword="null" /> <paramref name="valueFactory" />.
        /// </exception>
        public static TValue GetOrAdd<TKey, TArg, TValue>(
            this ConcurrentDictionary<TKey, TValue> dictionary, TKey key, TArg arg,
            Func<TKey, TArg, TValue> valueFactory)
            where TKey : notnull
        {
            dictionary.ThrowIfNull(nameof(dictionary));

            var factory = new AddFactory<TKey, TArg, TValue>(valueFactory, arg);
            return dictionary.GetOrAdd(key, factory.Produce);
        }

        /// <summary>
        /// Gets the current value or supplies a candidate for a missing key.
        /// </summary>
        /// <remarks>
        /// Concurrent calls can run the factory for the same key. Only one result can win the insertion.
        /// </remarks>
        /// <typeparam name="TKey">The type of the keys.</typeparam>
        /// <typeparam name="TArg1">The type of the first factory argument.</typeparam>
        /// <typeparam name="TArg2">The type of the second factory argument.</typeparam>
        /// <typeparam name="TValue">The type of the values.</typeparam>
        /// <param name="dictionary">The dictionary to update.</param>
        /// <param name="key">The key to look up.</param>
        /// <param name="arg1">The first argument after the key.</param>
        /// <param name="arg2">The second argument after the key.</param>
        /// <param name="valueFactory">The function that creates a value from the key and the supplied arguments.</param>
        /// <returns>The value this call added or the value another caller stored.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="dictionary" /> or <paramref name="key" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="NullReferenceException">
        /// The key is absent and the method calls a <see langword="null" /> <paramref name="valueFactory" />.
        /// </exception>
        public static TValue GetOrAdd<TKey, TArg1, TArg2, TValue>(
            this ConcurrentDictionary<TKey, TValue> dictionary, TKey key, TArg1 arg1, TArg2 arg2,
            Func<TKey, TArg1, TArg2, TValue> valueFactory)
            where TKey : notnull
        {
            dictionary.ThrowIfNull(nameof(dictionary));

            var factory = new AddFactory<TKey, TArg1, TArg2, TValue>(valueFactory, arg1, arg2);
            return dictionary.GetOrAdd(key, factory.Produce);
        }

        private sealed class AddFactory<TKey, TArg, TValue>
        {
            private readonly Func<TKey, TArg, TValue> _valueFactory;
            private readonly TArg _arg;

            public AddFactory(Func<TKey, TArg, TValue> valueFactory, TArg arg)
            {
                _valueFactory = valueFactory;
                _arg = arg;
            }

            public TValue Produce(TKey key)
            {
                return _valueFactory(key, _arg);
            }
        }

        private sealed class AddFactory<TKey, TArg1, TArg2, TValue>
        {
            private readonly Func<TKey, TArg1, TArg2, TValue> _valueFactory;
            private readonly TArg1 _arg1;
            private readonly TArg2 _arg2;

            public AddFactory(Func<TKey, TArg1, TArg2, TValue> valueFactory, TArg1 arg1, TArg2 arg2)
            {
                _valueFactory = valueFactory;
                _arg1 = arg1;
                _arg2 = arg2;
            }

            public TValue Produce(TKey key)
            {
                return _valueFactory(key, _arg1, _arg2);
            }
        }
    }
}
