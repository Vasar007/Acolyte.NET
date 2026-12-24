using System;
using System.Collections.Generic;
using Acolyte.Assertions;
using Acolyte.Common;

namespace Acolyte.Linq;

public static partial class EnumerableExtensions
{
    /// <summary>
    /// Searches for an element that satisfies the condition and returns the zero-based index of
    /// the first occurrence within the entire sequence.
    /// </summary>
    /// <typeparam name="TSource">
    /// The type of the elements of <paramref name="source" />.
    /// </typeparam>
    /// <param name="source">
    /// The <see cref="IEnumerable{TSource}" /> to find element index.
    /// </param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <returns>
    /// The zero-based index of the first occurrence of an element that satisfies
    /// <paramref name="predicate" />, if found; otherwise, it will return
    /// <see cref="Constants.NotFoundIndex" /> (it's equal to -1).
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />. -or-
    /// <paramref name="predicate" /> is <see langword="null" />.
    /// </exception>
    public static int IndexOf<TSource>(this IEnumerable<TSource> source,
        Func<TSource, bool> predicate)
    {
        predicate.ThrowIfNull();
        source.ThrowIfNull();

        int index = -1;
        foreach (TSource item in source)
        {
            checked { ++index; }

            if (predicate(item)) return index;
        }

        return Constants.NotFoundIndex;
    }

    /// <summary>
    /// Searches for an element that equals to the specified element and returns the zero-based
    /// index of the first occurrence within the entire sequence. The values are compared by
    /// using a specified <paramref name="comparer" />.
    /// </summary>
    /// <typeparam name="TSource">
    /// The type of the elements of <paramref name="source" />.
    /// </typeparam>
    /// <param name="source">
    /// The <see cref="IEnumerable{TSource}" /> to find element index.
    /// </param>
    /// <param name="value">Value to find index of.</param>
    /// <param name="comparer">
    /// The <see cref="IEqualityComparer{TSource}" /> implementation to use when
    /// comparing values, or <see langword="null" /> to use the default
    /// <see cref="EqualityComparer{TSource}" /> implementation for the
    /// <typeparamref name="TSource" /> type.
    /// </param>
    /// <returns>
    /// The zero-based index of the first occurrence of an element that equals to the
    /// <paramref name="value" />, if found; otherwise, it will return
    /// <see cref="Constants.NotFoundIndex" /> (it's equal to -1).
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />.
    /// </exception>
    public static int IndexOf<TSource>(this IEnumerable<TSource> source, TSource value,
        IEqualityComparer<TSource>? comparer)
    {
        source.ThrowIfNull();

        if (comparer is null || ReferenceEquals(comparer, EqualityComparer<TSource>.Default))
        {
            // These methods use the default comparer and can compare many items at one time.
            if (source is TSource[] array) return Array.IndexOf(array, value);
            if (source.GetType() == typeof(List<TSource>)) return ((List<TSource>) source).IndexOf(value);

            comparer = EqualityComparer<TSource>.Default;
        }

        int index = -1;
        foreach (TSource item in source)
        {
            checked { ++index; }

            if (comparer.Equals(item, value)) return index;
        }

        return Constants.NotFoundIndex;
    }

    /// <summary>
    /// Searches for an element that equals to the specified element and returns the zero-based
    /// index of the first occurrence within the entire sequence. The values are compared by
    /// using a default equality comparer.
    /// </summary>
    /// <typeparam name="TSource">
    /// The type of the elements of <paramref name="source" />.
    /// </typeparam>
    /// <param name="source">
    /// The <see cref="IEnumerable{TSource}" /> to find element index.
    /// </param>
    /// <param name="value">Value to find index of.</param>
    /// <returns>
    /// The zero-based index of the first occurrence of an element that equals to the
    /// <paramref name="value" />, if found; otherwise, it will return
    /// <see cref="Constants.NotFoundIndex" /> (it's equal to -1).
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />.
    /// </exception>
    public static int IndexOf<TSource>(this IEnumerable<TSource> source, TSource value)
    {
        return source.IndexOf(value, EqualityComparer<TSource>.Default);
    }
}
