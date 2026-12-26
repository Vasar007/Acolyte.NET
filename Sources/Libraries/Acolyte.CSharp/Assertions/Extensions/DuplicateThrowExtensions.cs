using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Acolyte.Assertions;

public static partial class ThrowsExtensions
{
    /// <summary>
    /// Rejects the first repeated item according to the default equality comparer.
    /// </summary>
    /// <remarks>
    /// The guard reads the input once and returns it as <see cref="IEnumerable{T}" />.
    /// If you need to read a single-use sequence again, materialize it before validation.
    /// </remarks>
    public static IEnumerable<T> ThrowIfContainsDuplicates<T>(
        [NotNull] this IEnumerable<T>? source,
        [CallerArgumentExpression(nameof(source))] string? paramName = null)
    {
        return source.ThrowIfContainsDuplicates(EqualityComparer<T>.Default, paramName);
    }

    /// <summary>
    /// Rejects the first repeated item according to the supplied comparer.
    /// </summary>
    /// <remarks>
    /// The guard reads the input once and returns it as <see cref="IEnumerable{T}" />.
    /// If you need to read a single-use sequence again, materialize it before validation.
    /// </remarks>
    /// <exception cref="ArgumentNullException">
    /// The sequence or comparer is null.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// The sequence contains two equal items.
    /// </exception>
    // A null literal cannot infer TComparer, so it still selects the parameter name overload.
    public static IEnumerable<T> ThrowIfContainsDuplicates<T, TComparer>(
        [NotNull] this IEnumerable<T>? source,
        TComparer comparer,
        [CallerArgumentExpression(nameof(source))] string? paramName = null)
        where TComparer : IEqualityComparer<T>
    {
        ArgumentNullException.ThrowIfNull(source, paramName);
        ArgumentNullException.ThrowIfNull(comparer);

        var items = source as T[];
        if (items is { Length: 0 }) return source;

        var seen = new HashSet<T>(comparer);
        if (items is not null)
        {
            const int maxReservedItems = 1024;
            const int maxReservedValueBytes = 16 * 1024;
            int limit = Math.Min(maxReservedItems, maxReservedValueBytes / Unsafe.SizeOf<T>());

            // Limit the reservation to eight times the number of distinct items seen so far.
            int reserveAfter = items.Length <= limit ? items.Length / 8 : -1;
            for (int i = 0; i < items.Length; ++i)
            {
                if (!seen.Add(items[i])) throw DuplicateItem(i, paramName);
                if (i == reserveAfter) seen.EnsureCapacity(items.Length);
            }

            return source;
        }

        foreach (T item in source)
        {
            if (!seen.Add(item)) throw DuplicateItem(seen.Count, paramName);
        }

        return source;
    }

    private static ArgumentException DuplicateItem(int index, string? paramName) =>
        new($"Duplicate item at index {index}.", paramName);
}
