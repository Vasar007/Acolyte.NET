using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Acolyte.Assertions;

public static partial class ThrowsExtensions
{
    /// <summary>
    /// Rejects a null or empty collection. The flag also rejects non-nullable collection types.
    /// </summary>
    [return: NotNull]
    public static TCollection ThrowIfNullOrEmpty<TCollection>(
        [NotNull] this TCollection? collection,
        bool assertOnPureValueTypes,
        [CallerArgumentExpression(nameof(collection))] string? paramName = null)
        where TCollection : IEnumerable
    {
        collection.ThrowIfNullValue(assertOnPureValueTypes, paramName);

        bool isEmpty = collection is ICollection items
            ? items.Count == 0
            : !collection.AnyNonGeneric();
        if (isEmpty)
        {
            throw new ArgumentException("The collection is empty.", paramName);
        }

        return collection;
    }

    /// <summary>
    /// Returns the collection unless it is null or empty.
    /// </summary>
    [return: NotNull]
    public static TCollection ThrowIfNullOrEmpty<TCollection>(
        [NotNull] this TCollection? collection,
        [CallerArgumentExpression(nameof(collection))] string? paramName = null)
        where TCollection : IEnumerable
    {
        return collection.ThrowIfNullOrEmpty(DefaultAssertOnPureValueTypes, paramName);
    }

    /// <summary>
    /// Rejects null items or dictionary values. The flag also rejects non-nullable collection types.
    /// </summary>
    [return: NotNull]
    public static TCollection ThrowIfContainsNullValue<TCollection>(
        [NotNull] this TCollection? collection,
        bool assertOnPureValueTypes,
        [CallerArgumentExpression(nameof(collection))] string? paramName = null)
        where TCollection : IEnumerable
    {
        collection.ThrowIfNullValue(assertOnPureValueTypes, paramName);

        IEnumerable items = collection is IDictionary dictionary ? dictionary.Values : collection;
        int index = -1;
        foreach (var item in items)
        {
            checked
            {
                ++index;
            }

            if (item is not null) continue;

            string itemName = paramName is null ? $"index {index}" : $"{paramName}[{index}]";
            throw new ArgumentException($"The item at {itemName} is null.", paramName);
        }

        return collection;
    }

    /// <summary>
    /// Rejects a null collection, a null item or a null value in an <see cref="IDictionary" />.
    /// </summary>
    [return: NotNull]
    public static TCollection ThrowIfContainsNullValue<TCollection>(
        [NotNull] this TCollection? collection,
        [CallerArgumentExpression(nameof(collection))] string? paramName = null)
        where TCollection : IEnumerable
    {
        return collection.ThrowIfContainsNullValue(DefaultAssertOnPureValueTypes, paramName);
    }

    /// <summary>
    /// Rejects null values. The flag also rejects a non-nullable dictionary value type.
    /// </summary>
    public static Dictionary<TKey, TValue> ThrowIfContainsNullValue<TKey, TValue>(
        [NotNull] this Dictionary<TKey, TValue>? collection,
        bool assertOnPureValueTypes,
        [CallerArgumentExpression(nameof(collection))] string? paramName = null)
        where TKey : notnull
    {
        ArgumentNullException.ThrowIfNull(collection, paramName);
        ValidateDictionaryValues(collection.Values, assertOnPureValueTypes, paramName);
        return collection;
    }

    /// <summary>
    /// Rejects null values. The flag also rejects a non-nullable dictionary value type.
    /// </summary>
    [return: NotNull]
    public static IReadOnlyDictionary<TKey, TValue> ThrowIfContainsNullValue<TKey, TValue>(
        [NotNull] this IReadOnlyDictionary<TKey, TValue?>? collection,
        bool assertOnPureValueTypes,
        [CallerArgumentExpression(nameof(collection))] string? paramName = null)
        where TKey : notnull
    {
        ArgumentNullException.ThrowIfNull(collection, paramName);
        ValidateDictionaryValues(collection.Values, assertOnPureValueTypes, paramName);

        // The guard above ruled out null values.
        return collection!;
    }

    /// <summary>
    /// Rejects a null dictionary or a null value.
    /// </summary>
    [return: NotNull]
    public static IReadOnlyDictionary<TKey, TValue> ThrowIfContainsNullValue<TKey, TValue>(
        [NotNull] this IReadOnlyDictionary<TKey, TValue?>? collection,
        [CallerArgumentExpression(nameof(collection))] string? paramName = null)
        where TKey : notnull
    {
        return collection.ThrowIfContainsNullValue(DefaultAssertOnPureValueTypes, paramName);
    }

    /// <summary>
    /// Rejects a null collection or a null reference in it.
    /// </summary>
    [return: NotNull]
    public static TCollection ThrowIfContainsNull<TCollection>(
        [NotNull] this TCollection? collection,
        [CallerArgumentExpression(nameof(collection))] string? paramName = null)
        where TCollection : class, IEnumerable
    {
        return collection.ThrowIfContainsNullValue(paramName);
    }

    /// <summary>
    /// Rejects a null dictionary or a null reference in its values.
    /// </summary>
    [return: NotNull]
    public static IReadOnlyDictionary<TKey, TValue> ThrowIfContainsNull<TKey, TValue>(
        [NotNull] this IReadOnlyDictionary<TKey, TValue?>? collection,
        [CallerArgumentExpression(nameof(collection))] string? paramName = null)
        where TKey : notnull
        where TValue : class?
    {
        return collection.ThrowIfContainsNullValue(paramName);
    }

    private static void ValidateDictionaryValues<TValue>(
        IEnumerable<TValue> values, bool assertOnPureValueTypes, string? paramName)
    {
        if (assertOnPureValueTypes && default(TValue) is not null)
        {
            throw new ArgumentException($"The value type {typeof(TValue).Name} cannot be null.", paramName);
        }

        values.ThrowIfContainsNullValue(paramName);
    }

    private static bool AnyNonGeneric(this IEnumerable source)
    {
        var enumerator = source.GetEnumerator();
        using var disposable = enumerator as IDisposable;
        return enumerator.MoveNext();
    }
}
