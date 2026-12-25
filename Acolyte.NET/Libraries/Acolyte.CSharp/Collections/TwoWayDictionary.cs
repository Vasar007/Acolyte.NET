using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Acolyte.Assertions;

namespace Acolyte.Collections;

/// <summary>
/// Maps each key to one value and each value back to its key.
/// </summary>
/// <remarks>
/// The two indexes use separate writes. If multiple threads can change the dictionary, synchronize access.
/// </remarks>
/// <typeparam name="TKey">The key type. Keys must be unique and non-null.</typeparam>
/// <typeparam name="TValue">The value type. Values must be unique and non-null.</typeparam>
public class TwoWayDictionary<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>>,
    IEnumerable
    where TKey : notnull
    where TValue : notnull
{
    /// <summary>
    /// Maps each key to its value.
    /// </summary>
    protected readonly IDictionary<TKey, TValue> FwdDictionary;
    /// <summary>
    /// Maps each value back to its key.
    /// </summary>
    protected readonly IDictionary<TValue, TKey> RevDictionary;

    /// <summary>
    /// Creates an empty dictionary with the default comparers.
    /// </summary>
    public TwoWayDictionary()
        : this((IEqualityComparer<TKey>?) null, (IEqualityComparer<TValue>?) null)
    {
    }

    /// <summary>
    /// Creates an empty dictionary with a custom key comparer.
    /// </summary>
    /// <param name="keyComparer">The key comparer, or <see langword="null" /> for the default key comparer.</param>
    public TwoWayDictionary(
        IEqualityComparer<TKey> keyComparer)
        : this(keyComparer, null)
    {
    }

    /// <summary>
    /// Creates an empty dictionary with a custom value comparer.
    /// </summary>
    /// <param name="valueComparer">The value comparer, or <see langword="null" /> for the default value comparer.</param>
    public TwoWayDictionary(
        IEqualityComparer<TValue> valueComparer)
        : this(null, valueComparer)
    {
    }

    /// <summary>
    /// Creates an empty dictionary with independent comparers for keys and values.
    /// </summary>
    /// <param name="keyComparer">The key comparer, or <see langword="null" /> for the default key comparer.</param>
    /// <param name="valueComparer">The value comparer, or <see langword="null" /> for the default value comparer.</param>
    public TwoWayDictionary(
        IEqualityComparer<TKey>? keyComparer,
        IEqualityComparer<TValue>? valueComparer)
        : this(new Dictionary<TKey, TValue>(keyComparer),
               new Dictionary<TValue, TKey>(valueComparer))
    {
    }

    /// <summary>
    /// Uses the supplied dictionaries as the forward and reverse indexes.
    /// </summary>
    /// <remarks>
    /// The constructor uses both dictionaries directly. The caller must supply matching entries.
    /// Both dictionaries must accept each change. If one of them refuses a change or throws, for example because it is read-only,
    /// only one half of a pair can stay. If a comparer of a <see cref="Dictionary{TKey, TValue}" /> fails, the class corrects the other half.
    /// The correction calls the comparer again, so it needs a comparer that works at this moment.
    /// </remarks>
    /// <param name="fwdDictionary">The mapping from keys to values.</param>
    /// <param name="revDictionary">The inverse mapping from values to keys.</param>
    protected TwoWayDictionary(
        IDictionary<TKey, TValue> fwdDictionary,
        IDictionary<TValue, TKey> revDictionary)
    {
        FwdDictionary = fwdDictionary;
        RevDictionary = revDictionary;
    }

    /// <summary>
    /// Gets the value for a key.
    /// </summary>
    /// <param name="key">The key to look up.</param>
    /// <returns>The associated value.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="key" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="KeyNotFoundException">
    /// The dictionary does not contain <paramref name="key" />.
    /// </exception>
    public TValue this[TKey key] => FwdDictionary[key];
    /// <summary>
    /// Gets the key for a value.
    /// </summary>
    /// <param name="val">The value to look up.</param>
    /// <returns>The associated key.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="val" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="KeyNotFoundException">
    /// The dictionary does not contain <paramref name="val" />.
    /// </exception>
    public TKey this[TValue val] => RevDictionary[val];

    /// <summary>
    /// Copies the keys from the forward index.
    /// </summary>
    /// <returns>A list of keys that does not reflect later changes.</returns>
    public IReadOnlyList<TKey> GetKeys()
    {
        return new List<TKey>(FwdDictionary.Keys);
    }

    /// <summary>
    /// Copies the values from the forward index.
    /// </summary>
    /// <returns>A list of values that does not reflect later changes.</returns>
    public IReadOnlyList<TValue> GetValues()
    {
        return new List<TValue>(FwdDictionary.Values);
    }

    /// <summary>
    /// Adds a pair to both indexes without replacing an existing entry.
    /// </summary>
    /// <param name="key">The new key.</param>
    /// <param name="value">The new value.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="key" /> or <paramref name="value" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Both the key and the value already occur in the dictionary.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Only one side of the pair already occurs in the dictionary.
    /// </exception>
    public virtual void Add(TKey key, TValue value)
    {
        key.ThrowIfNullValue();
        value.ThrowIfNullValue();

        try
        {
            FwdDictionary.Add(key, value);
        }
        catch (ArgumentException ex)
        {
            // An index or a comparer can reject the key too, so first find out if the key is there.
            if (!FwdDictionary.TryGetValue(key, out TValue? existing))
            {
                throw;
            }

            if (RevDictionary.ContainsKey(value))
            {
                throw new ArgumentException(
                    TwoWayDictionaryExceptions.KeyAndValueAlreadyAdded(key, value), ex
                );
            }

            throw new InvalidOperationException(
                TwoWayDictionaryExceptions.ItemWithSameKey(existing, key, value), ex
            );
        }

        try
        {
            RevDictionary.Add(value, key);
        }
        catch (ArgumentException ex)
        {
            FwdDictionary.Remove(key);

            if (!RevDictionary.TryGetValue(value, out TKey? existing))
            {
                throw;
            }

            throw new InvalidOperationException(
                TwoWayDictionaryExceptions.KeyWithSameValue(existing, key, value), ex
            );
        }
        catch (Exception)
        {
            // A value comparer can fail too. Do not keep only one half of the pair.
            FwdDictionary.Remove(key);
            throw;
        }
    }

    /// <summary>
    /// Removes the pair from both indexes if the key exists.
    /// </summary>
    /// <param name="key">The key to look up.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="key" /> is <see langword="null" />.
    /// </exception>
    public virtual void RemoveByKey(TKey key)
    {
        if (TryGetValue(key, out TValue? value))
        {
            FwdDictionary.Remove(key);
            RemoveCounterpart(FwdDictionary, RevDictionary, value);
        }
    }

    /// <summary>
    /// Removes the pair from both indexes if the value exists.
    /// </summary>
    /// <param name="value">The value to look up.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value" /> is <see langword="null" />.
    /// </exception>
    public virtual void RemoveByValue(TValue value)
    {
        if (TryGetKey(value, out TKey? key))
        {
            FwdDictionary.Remove(key);
            RemoveCounterpart(FwdDictionary, RevDictionary, value);
        }
    }

    /// <summary>
    /// Looks up a value by its key.
    /// </summary>
    /// <param name="key">The key to look up.</param>
    /// <param name="value">The associated value, or the default value of its type if the key is absent.</param>
    /// <returns><see langword="true" /> if the dictionary contains the key.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="key" /> is <see langword="null" />.
    /// </exception>
    public bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value)
    {
        return FwdDictionary.TryGetValue(key, out value);
    }

    /// <summary>
    /// Looks up a key by its value.
    /// </summary>
    /// <param name="value">The value to look up.</param>
    /// <param name="key">The associated key, or the default value of its type if the value is absent.</param>
    /// <returns><see langword="true" /> if the dictionary contains the value.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value" /> is <see langword="null" />.
    /// </exception>
    public bool TryGetKey(TValue value, [MaybeNullWhen(false)] out TKey key)
    {
        return RevDictionary.TryGetValue(value, out key);
    }

    /// <summary>
    /// Tests whether the dictionary contains the specified value.
    /// </summary>
    /// <param name="value">The value to look up.</param>
    /// <returns><see langword="true" /> if the value exists.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value" /> is <see langword="null" />.
    /// </exception>
    public bool ContainsValue(TValue value)
    {
        return RevDictionary.ContainsKey(value);
    }

    /// <summary>
    /// Tests whether the dictionary contains the specified key.
    /// </summary>
    /// <param name="key">The key to look up.</param>
    /// <returns><see langword="true" /> if the key exists.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="key" /> is <see langword="null" />.
    /// </exception>
    public bool ContainsKey(TKey key)
    {
        return FwdDictionary.ContainsKey(key);
    }

    /// <summary>
    /// Removes all pairs from both indexes.
    /// </summary>
    public virtual void Clear()
    {
        FwdDictionary.Clear();
        RevDictionary.Clear();
    }

    private protected static void RemoveCounterpart<T1, T2>(
        IDictionary<T1, T2> changedIndex,
        IDictionary<T2, T1> otherIndex,
        T2 target)
    {
        try
        {
            otherIndex.Remove(target);
        }
        catch
        {
            // A comparer can fail. The caller can also spell the item in another way, so restore the stored pair.
            KeyValuePair<T2, T1> stored = otherIndex.First(pair => !changedIndex.ContainsKey(pair.Value));
            changedIndex.Add(stored.Value, stored.Key);
            throw;
        }
    }

    /// <summary>
    /// Gets the values from the forward index.
    /// </summary>
    public IEnumerable<TValue> Values => FwdDictionary.Values;

    #region IEnumerator<KeyValuePair<TKey, TValue>> Implementation

    /// <summary>
    /// Enumerates pairs from the forward index.
    /// </summary>
    /// <returns>An enumerator that yields each key and its associated value.</returns>
    public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
    {
        return FwdDictionary.GetEnumerator();
    }

    #endregion

    #region IEnumerable Implementation

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    #endregion
}
