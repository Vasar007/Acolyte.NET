using System;
using System.Collections.Generic;
using System.Linq;
using Acolyte.Assertions;
using Acolyte.Common;

namespace Acolyte.Linq;

public static partial class EnumerableExtensions
{
    #region Min For Generic Types With Comparer

    /// <summary>
    /// Returns the minimum value in a generic sequence with provided comparer.
    /// </summary>
    /// <typeparam name="TSource">
    /// The type of the elements of <paramref name="source" />.
    /// </typeparam>
    /// <param name="source">
    /// A sequence of values to determine the minimum value of.
    /// </param>
    /// <param name="comparer">
    /// The <see cref="IComparer{TSource}" /> implementation to use when
    /// comparing values, or <see langword="null" /> to use the default
    /// <see cref="Comparer{TSource}" /> implementation for the
    /// <typeparamref name="TSource" /> type.
    /// </param>
    /// <returns>
    /// The minimum value in the sequence.
    /// If <paramref name="source" /> contains no elements and <typeparamref name="TSource" />
    /// can be <see langword="null" />, the result is <see langword="null" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// <paramref name="source" /> contains no elements and <typeparamref name="TSource" />
    /// cannot be <see langword="null" />.
    /// </exception>
    [Obsolete("Use \"System.Linq.Enumerable.Min\" instead. This method will be removed in next major version.", error: false)]
    public static TSource? Min<TSource>(this IEnumerable<TSource> source,
        IComparer<TSource>? comparer)
    {
        return Enumerable.Min(source, comparer);
    }

    #endregion

    #region Min By Key

    /// <summary>
    /// Retrieves minimum element by key in a generic sequence.
    /// </summary>
    /// <typeparam name="TSource">
    /// The type of the elements of <paramref name="source" />.
    /// </typeparam>
    /// <typeparam name="TKey">Type of key item to compare.</typeparam>
    /// <param name="source">
    /// A sequence of values to determine the minimum by key element of.
    /// </param>
    /// <param name="keySelector">Selector that transform source item to key item.</param>
    /// <param name="comparer">
    /// The <see cref="IComparer{TKey}" /> implementation to use when
    /// comparing keys, or <see langword="null" /> to use the default
    /// <see cref="Comparer{TKey}" /> implementation for the
    /// <typeparamref name="TKey" /> type.
    /// </param>
    /// <returns>
    /// The minimum by key element in the sequence.
    /// If <paramref name="source" /> contains no elements and <typeparamref name="TSource" />
    /// can be <see langword="null" />, the result is <see langword="null" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />. -or-
    /// <paramref name="keySelector" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// <paramref name="source" /> contains no elements and <typeparamref name="TSource" />
    /// cannot be <see langword="null" />.
    /// </exception>
    [Obsolete("Use \"System.Linq.Enumerable.MinBy\" instead. This method will be removed in next major version.", error: false)]
    public static TSource? MinBy<TSource, TKey>(this IEnumerable<TSource> source,
        Func<TSource, TKey> keySelector, IComparer<TKey>? comparer)
    {
        return FindExtremeBy(source, keySelector, comparer, findMaximum: false);
    }

    /// <summary>
    /// Retrieves minimum element by key in a generic sequence with default key comparer of type
    /// <typeparamref name="TKey" />.
    /// </summary>
    /// <typeparam name="TSource">
    /// The type of the elements of <paramref name="source" />.
    /// </typeparam>
    /// <typeparam name="TKey">Type of key item to compare.</typeparam>
    /// <param name="source">
    /// A sequence of values to determine the minimum by key element of.
    /// </param>
    /// <param name="keySelector">Selector that transform source item to key item.</param>
    /// <returns>
    /// The minimum by key element in the sequence.
    /// If <paramref name="source" /> contains no elements and <typeparamref name="TSource" />
    /// can be <see langword="null" />, the result is <see langword="null" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />. -or-
    /// <paramref name="keySelector" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// <paramref name="source" /> contains no elements and <typeparamref name="TSource" />
    /// cannot be <see langword="null" />.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// The values of <paramref name="keySelector" /> implement neither <see cref="IComparable" />
    /// nor <see cref="IComparable{TKey}" />.
    /// </exception>
    [Obsolete("Use \"System.Linq.Enumerable.MinBy\" instead. This method will be removed in next major version.", error: false)]
    public static TSource? MinBy<TSource, TKey>(this IEnumerable<TSource> source,
        Func<TSource, TKey> keySelector)
    {
        return source.MinBy(keySelector, Comparer<TKey>.Default);
    }

    private static TSource? FindExtremeBy<TSource, TKey>(IEnumerable<TSource> source,
        Func<TSource, TKey> keySelector, IComparer<TKey>? comparer, bool findMaximum)
    {
        source.ThrowIfNull();
        keySelector.ThrowIfNull();
        comparer ??= Comparer<TKey>.Default;

        using IEnumerator<TSource> enumerator = source.GetEnumerator();
        if (!enumerator.MoveNext())
        {
            return default(TSource) is null ? default : throw Error.NoElements();
        }

        TSource extremeValue = enumerator.Current;
        TKey extremeKey = keySelector(extremeValue);

        while (enumerator.MoveNext())
        {
            TSource element = enumerator.Current;
            TKey elementKey = keySelector(element);

            int order = comparer.Compare(elementKey, extremeKey);
            if (findMaximum ? order > 0 : order < 0)
            {
                extremeValue = element;
                extremeKey = elementKey;
            }
        }

        return extremeValue;
    }

    #endregion
}
