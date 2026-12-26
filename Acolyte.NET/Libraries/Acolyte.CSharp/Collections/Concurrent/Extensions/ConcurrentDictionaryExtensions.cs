using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Acolyte.Assertions;
using Acolyte.Basic.Disposal;

namespace Acolyte.Collections.Concurrent;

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
        dictionary.ThrowIfNull();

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
        dictionary.ThrowIfNull();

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
        dictionary.ThrowIfNull();

        return dictionary.TryRemove(pair.Key, out value);
    }

    /// <summary>
    /// Removes each key seen during enumeration and disposes the removed value.
    /// </summary>
    /// <remarks>
    /// Stop concurrent writes first. A key that another thread adds during the call can stay in the dictionary.
    /// The method disposes only the values that it removed. A disposal failure does not interrupt the loop.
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
            // Another thread can replace or remove the value after the enumeration returned it.
            if (dictionary.TryRemove(pair, out TValue? removedValue))
            {
                removedValue.DisposeSafe();
            }
        }
    }

    /// <summary>
    /// Gets or adds a value and reports if this call stored it.
    /// </summary>
    /// <remarks>
    /// Concurrent callers can run their factories for the same key. Only one of them stores its value.
    /// If another caller removes the key, a second one can store its value too.
    /// The method does not dispose the other values, because a factory can return a shared object.
    /// A stored value can be <see langword="null" /> if the factory returned it.
    /// </remarks>
    /// <typeparam name="TKey">The type of the keys.</typeparam>
    /// <typeparam name="TValue">The type of the values.</typeparam>
    /// <param name="dictionary">The dictionary to update.</param>
    /// <param name="key">The key to look up.</param>
    /// <param name="addValueFactory">The function that can supply a value for a missing key.</param>
    /// <param name="value">The value that the dictionary holds for the key.</param>
    /// <returns><see langword="true" /> if this call stored the value, or <see langword="false" /> if the key already existed.</returns>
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
    /// Gets or adds a value and reports if this call stored it.
    /// </summary>
    /// <remarks>
    /// Concurrent callers can run their factories for the same key. Only one of them stores its value.
    /// If another caller removes the key, a second one can store its value too.
    /// The method does not dispose the other values, because a factory can return a shared object.
    /// A stored value can be <see langword="null" /> if the factory returned it.
    /// </remarks>
    /// <typeparam name="TKey">The type of the keys.</typeparam>
    /// <typeparam name="TValue">The type of the values.</typeparam>
    /// <param name="dictionary">The dictionary to update.</param>
    /// <param name="key">The key to look up.</param>
    /// <param name="addValueFactory">The function that can supply a value for a missing key.</param>
    /// <param name="allowNullValues">Whether the factory can return <see langword="null" />. This option does not filter existing values.</param>
    /// <param name="value">The value that the dictionary holds for the key.</param>
    /// <returns><see langword="true" /> if this call stored the value, or <see langword="false" /> if the key already existed.</returns>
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
        dictionary.ThrowIfNull();
        key.ThrowIfNullValue();
        addValueFactory.ThrowIfNull();

        // The factory can read the variable that the caller passes as value, so do not write to it before the factory runs.
        if (dictionary.TryGetValue(key, out TValue? existing))
        {
            value = existing;
            return false;
        }

        TValue? newValue = addValueFactory(key);
        if (newValue is null && !allowNullValues)
        {
            throw new NotSupportedException($"A new value cannot be null. Key: {key}");
        }

        while (!dictionary.TryAdd(key, newValue!))
        {
            // Another call stored its value first. If a third one removed it again, try to store the same value.
            if (dictionary.TryGetValue(key, out value)) return false;
        }

        value = newValue!;
        return true;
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
    /// <paramref name="dictionary" />, <paramref name="key" /> or <paramref name="valueFactory" /> is <see langword="null" />.
    /// </exception>
    [Obsolete("Use \"System.Collections.Concurrent.ConcurrentDictionary.GetOrAdd\" instead. This method will be removed in next major version.", error: false)]
    public static TValue GetOrAdd<TKey, TArg, TValue>(
        this ConcurrentDictionary<TKey, TValue> dictionary, TKey key, TArg arg,
        Func<TKey, TArg, TValue> valueFactory)
        where TKey : notnull
    {
        dictionary.ThrowIfNull();
        key.ThrowIfNullValue();
        valueFactory.ThrowIfNull();

        return dictionary.GetOrAdd(
            key,
            static (newKey, state) => state.valueFactory(newKey, state.arg),
            (valueFactory, arg)
        );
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
    /// <paramref name="dictionary" />, <paramref name="key" /> or <paramref name="valueFactory" /> is <see langword="null" />.
    /// </exception>
    public static TValue GetOrAdd<TKey, TArg1, TArg2, TValue>(
        this ConcurrentDictionary<TKey, TValue> dictionary, TKey key, TArg1 arg1, TArg2 arg2,
        Func<TKey, TArg1, TArg2, TValue> valueFactory)
        where TKey : notnull
    {
        dictionary.ThrowIfNull();
        key.ThrowIfNullValue();
        valueFactory.ThrowIfNull();

        return dictionary.GetOrAdd(
            key,
            static (newKey, state) => state.valueFactory(newKey, state.arg1, state.arg2),
            (valueFactory, arg1, arg2)
        );
    }
}
