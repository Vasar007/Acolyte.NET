using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Acolyte.Assertions;

namespace Acolyte.Collections
{
    /// <summary>
    /// Contains extension methods to simplify work with associative collections.
    /// </summary>
    public static class DictionaryExtensions
    {
        #region Try Get Key

        /// <summary>
        /// Finds the key of the first matching entry in enumeration order.
        /// </summary>
        /// <typeparam name="TKey">The type of the keys.</typeparam>
        /// <typeparam name="TValue">The type of the values.</typeparam>
        /// <param name="dictionary">The dictionary to search.</param>
        /// <param name="predicate">The function that tests each entry.</param>
        /// <param name="key">The key of the matching entry, or the default key if no entry matches.</param>
        /// <returns><see langword="true" /> if an entry matches, even if its key equals the default.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="dictionary" /> or <paramref name="predicate" /> is <see langword="null" />.
        /// </exception>
        public static bool TryGetKey<TKey, TValue>(
            this IDictionary<TKey, TValue> dictionary,
            Func<KeyValuePair<TKey, TValue>, bool> predicate,
            [NotNullWhen(true)] out TKey? key)
            where TKey : notnull
        {
            dictionary.ThrowIfNull(nameof(dictionary));
            predicate.ThrowIfNull(nameof(predicate));

            // Use plain old foreach loop because LINQ does not help us to detect if dictionary
            // contains required key or not (e.g. the key is suitable and equal to default).
            foreach (KeyValuePair<TKey, TValue> kvPair in dictionary)
            {
                if (predicate(kvPair))
                {
                    key = kvPair.Key;
                    return true;
                }
            }

            key = default;
            return false;
        }

        /// <summary>
        /// Finds the key of the first matching entry in enumeration order.
        /// </summary>
        /// <typeparam name="TKey">The type of the keys.</typeparam>
        /// <typeparam name="TValue">The type of the values.</typeparam>
        /// <param name="dictionary">The dictionary to search.</param>
        /// <param name="predicate">The function that tests each key.</param>
        /// <param name="key">The key of the matching entry, or the default key if no entry matches.</param>
        /// <returns><see langword="true" /> if an entry matches, even if its key equals the default.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="dictionary" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="NullReferenceException">
        /// <paramref name="predicate" /> is <see langword="null" /> and the dictionary contains an entry.
        /// </exception>
        public static bool TryGetKey<TKey, TValue>(
            this IDictionary<TKey, TValue> dictionary,
            Func<TKey, bool> predicate,
            [NotNullWhen(true)] out TKey? key)
            where TKey : notnull
        {
            return dictionary.TryGetKey(kvPair => predicate(kvPair.Key), out key);
        }

        /// <summary>
        /// Finds the key of the first matching entry in enumeration order.
        /// </summary>
        /// <typeparam name="TKey">The type of the keys.</typeparam>
        /// <typeparam name="TValue">The type of the values.</typeparam>
        /// <param name="dictionary">The dictionary to search.</param>
        /// <param name="predicate">The function that tests each value.</param>
        /// <param name="key">The key of the matching entry, or the default key if no entry matches.</param>
        /// <returns><see langword="true" /> if an entry matches, even if its key equals the default.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="dictionary" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="NullReferenceException">
        /// <paramref name="predicate" /> is <see langword="null" /> and the dictionary contains an entry.
        /// </exception>
        public static bool TryGetKey<TKey, TValue>(
            this IDictionary<TKey, TValue> dictionary,
            Func<TValue, bool> predicate,
            [NotNullWhen(true)] out TKey? key)
            where TKey : notnull
        {
            return dictionary.TryGetKey(kvPair => predicate(kvPair.Value), out key);
        }

        #endregion

        #region Try Get Value

        /// <summary>
        /// Finds the value of the first matching entry in enumeration order.
        /// </summary>
        /// <typeparam name="TKey">The type of the keys.</typeparam>
        /// <typeparam name="TValue">The type of the values.</typeparam>
        /// <param name="dictionary">The dictionary to search.</param>
        /// <param name="predicate">The function that tests each entry.</param>
        /// <param name="value">The value of the matching entry, or the default value if no entry matches.</param>
        /// <returns><see langword="true" /> if an entry matches, even if its value equals the default.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="dictionary" /> or <paramref name="predicate" /> is <see langword="null" />.
        /// </exception>
        public static bool TryGetValue<TKey, TValue>(
            this IDictionary<TKey, TValue> dictionary,
            Func<KeyValuePair<TKey, TValue>, bool> predicate,
            [MaybeNullWhen(false)] out TValue value)
            where TKey : notnull
        {
            dictionary.ThrowIfNull(nameof(dictionary));
            predicate.ThrowIfNull(nameof(predicate));

            // Use plain old foreach loop because LINQ does not help us to detect if dictionary
            // contains required value or not (e.g. the value is suitable and equal to default).
            foreach (KeyValuePair<TKey, TValue> kvPair in dictionary)
            {
                if (predicate(kvPair))
                {
                    value = kvPair.Value;
                    return true;
                }
            }

            value = default;
            return false;
        }

        /// <summary>
        /// Finds the value of the first matching entry in enumeration order.
        /// </summary>
        /// <typeparam name="TKey">The type of the keys.</typeparam>
        /// <typeparam name="TValue">The type of the values.</typeparam>
        /// <param name="dictionary">The dictionary to search.</param>
        /// <param name="predicate">The function that tests each key.</param>
        /// <param name="value">The value of the matching entry, or the default value if no entry matches.</param>
        /// <returns><see langword="true" /> if an entry matches, even if its value equals the default.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="dictionary" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="NullReferenceException">
        /// <paramref name="predicate" /> is <see langword="null" /> and the dictionary contains an entry.
        /// </exception>
        public static bool TryGetValue<TKey, TValue>(
            this IDictionary<TKey, TValue> dictionary,
            Func<TKey, bool> predicate,
            [MaybeNullWhen(false)] out TValue value)
            where TKey : notnull
        {
            return dictionary.TryGetValue(kvPair => predicate(kvPair.Key), out value);
        }

        /// <summary>
        /// Finds the value of the first matching entry in enumeration order.
        /// </summary>
        /// <typeparam name="TKey">The type of the keys.</typeparam>
        /// <typeparam name="TValue">The type of the values.</typeparam>
        /// <param name="dictionary">The dictionary to search.</param>
        /// <param name="predicate">The function that tests each value.</param>
        /// <param name="value">The value of the matching entry, or the default value if no entry matches.</param>
        /// <returns><see langword="true" /> if an entry matches, even if its value equals the default.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="dictionary" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="NullReferenceException">
        /// <paramref name="predicate" /> is <see langword="null" /> and the dictionary contains an entry.
        /// </exception>
        public static bool TryGetValue<TKey, TValue>(
            this IDictionary<TKey, TValue> dictionary,
            Func<TValue, bool> predicate,
            [MaybeNullWhen(false)] out TValue value)
            where TKey : notnull
        {
            return dictionary.TryGetValue(kvPair => predicate(kvPair.Value), out value);
        }

        #endregion

        #region Get Or Create

        /// <summary>
        /// Returns an existing value or creates and stores a value for a missing key.
        /// </summary>
        /// <remarks>
        /// The lookup and write are separate operations. Synchronize concurrent changes to the dictionary.
        /// </remarks>
        /// <typeparam name="TKey">The type of the keys.</typeparam>
        /// <typeparam name="TValue">The type of the values.</typeparam>
        /// <param name="dictionary">The dictionary to read and update.</param>
        /// <param name="key">The key to look up.</param>
        /// <param name="newValueGetter">The function to call if the key is missing.</param>
        /// <returns>The existing or newly created value.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="dictionary" />, <paramref name="key" /> or <paramref name="newValueGetter" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="NotSupportedException">
        /// The key is missing and the dictionary does not support insertion.
        /// </exception>
        public static TValue GetOrCreate<TKey, TValue>(
            this IDictionary<TKey, TValue> dictionary,
            [DisallowNull] TKey key,
            Func<TValue> newValueGetter)
            where TKey : notnull
        {
            dictionary.ThrowIfNull(nameof(dictionary));
            key.ThrowIfNullValue(nameof(key));
            newValueGetter.ThrowIfNull(nameof(newValueGetter));

            if (!dictionary.TryGetValue(key, out TValue? value))
            {
                value = newValueGetter();
                dictionary[key] = value;
            }

            return value;
        }

        #endregion

        #region Add Or Update

        /// <summary>
        /// Creates a value for a missing key or replaces the value for an existing key.
        /// </summary>
        /// <remarks>
        /// The lookup and write are separate operations. Synchronize concurrent changes to the dictionary.
        /// </remarks>
        /// <typeparam name="TKey">The type of the keys.</typeparam>
        /// <typeparam name="TValue">The type of the values.</typeparam>
        /// <param name="dictionary">The dictionary to read and update.</param>
        /// <param name="key">The key to look up.</param>
        /// <param name="newValue">The function that creates a value for a missing key.</param>
        /// <param name="updateValue">The function that maps the existing value to its replacement.</param>
        /// <returns>The value written to the dictionary.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="dictionary" />, <paramref name="key" />, <paramref name="newValue" /> or <paramref name="updateValue" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="NotSupportedException">
        /// The dictionary does not support the requested change.
        /// </exception>
        public static TValue AddOrUpdate<TKey, TValue>(
            this IDictionary<TKey, TValue> dictionary,
            [DisallowNull] TKey key,
            Func<TValue> newValue,
            Func<TValue, TValue> updateValue)
            where TKey : notnull
        {
            dictionary.ThrowIfNull(nameof(dictionary));
            key.ThrowIfNullValue(nameof(key), assertOnPureValueTypes: false);
            newValue.ThrowIfNull(nameof(newValue));
            updateValue.ThrowIfNull(nameof(updateValue));

            if (dictionary.TryGetValue(key, out TValue? value))
            {
                value = updateValue(value);
                dictionary[key] = value;
            }
            else
            {
                value = newValue();
                dictionary.Add(key, value);
            }

            return value;
        }

        #endregion
    }
}
