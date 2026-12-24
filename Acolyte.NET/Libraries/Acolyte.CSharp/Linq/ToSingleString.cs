using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Acolyte.Assertions;
using Acolyte.Common;
using Acolyte.Functions;

namespace Acolyte.Linq;

public static partial class EnumerableExtensions
{
    /// <summary>
    /// Transforms sequence to the string.
    /// </summary>
    /// <typeparam name="TSource">
    /// The type of the elements of <paramref name="source" />.
    /// </typeparam>
    /// <param name="source">A sequence of values to convert to string.</param>
    /// <returns>
    /// The string which represent converted value of sequence or special message if
    /// <paramref name="source" /> is <see langword="null" /> or contains no elements.
    /// </returns>
    public static string ToSingleString<TSource>(this IEnumerable<TSource>? source)
    {
        return JoinItems(
            source,
            emptyCollectionMessage: Strings.DefaultEmptyCollectionMessage,
            separator: Strings.DefaultItemSeparator,
            selector: null
        );
    }

    /// <summary>
    /// Transforms sequence to the string or returns message when sequence contains no elements.
    /// </summary>
    /// <typeparam name="TSource">
    /// The type of the elements of <paramref name="source" />.
    /// </typeparam>
    /// <param name="source">A sequence of values to convert to string.</param>
    /// <param name="emptyCollectionMessage">
    /// The string to return if <paramref name="source" /> is <see langword="null" /> or
    /// contains no elements.
    /// </param>
    /// <returns>
    /// The string which represent converted value of sequence or special message if
    /// <paramref name="source" /> is <see langword="null" /> or contains no elements.
    /// </returns>
    public static string ToSingleString<TSource>(this IEnumerable<TSource>? source,
        string? emptyCollectionMessage)
    {
        return JoinItems(
            source,
            emptyCollectionMessage: emptyCollectionMessage,
            separator: Strings.DefaultItemSeparator,
            selector: null
        );
    }

    /// <summary>
    /// Transforms sequence to the string or returns message when sequence contains no elements.
    /// </summary>
    /// <typeparam name="TSource">
    /// The type of the elements of <paramref name="source" />
    /// .</typeparam>
    /// <param name="source">A sequence of values to convert to string.</param>
    /// <param name="emptyCollectionMessage">
    /// The string to return if <paramref name="source" /> is <see langword="null" /> or
    /// contains no elements.
    /// </param>
    /// <param name="separator">
    /// The string to use as a separator. <paramref name="separator" /> is included in the
    /// returned string only if values has more than one element.
    /// </param>
    /// <returns>
    /// The string which represent converted value of sequence or special message if
    /// <paramref name="source" /> is <see langword="null" /> or contains no elements.
    /// </returns>
    public static string ToSingleString<TSource>(this IEnumerable<TSource>? source,
        string? emptyCollectionMessage, string? separator)
    {
        return JoinItems(
            source,
            emptyCollectionMessage: emptyCollectionMessage,
            separator: separator,
            selector: null
        );
    }

    /// <summary>
    /// Invokes a transform function on each element of a sequence and transforms sequence to
    /// the string.
    /// </summary>
    /// <typeparam name="TSource">
    /// The type of the elements of <paramref name="source" />.
    /// </typeparam>
    /// <param name="source">A sequence of values to convert to string.</param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>
    /// The string which represent converted value of sequence or special message if
    /// <paramref name="source" /> is <see langword="null" /> or contains no elements.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="selector" /> is <see langword="null" />.
    /// </exception>
    public static string ToSingleString<TSource>(this IEnumerable<TSource>? source,
        Func<TSource, string> selector)
    {
        return source.ToSingleString(
            emptyCollectionMessage: Strings.DefaultEmptyCollectionMessage,
            separator: Strings.DefaultItemSeparator,
            selector: selector
        );
    }

    /// <summary>
    /// Invokes a transform function on each element of a sequence and transforms sequence to
    /// the string or returns message when sequence contains no elements.
    /// </summary>
    /// <typeparam name="TSource">
    /// The type of the elements of <paramref name="source" />.
    /// </typeparam>
    /// <param name="source">A sequence of values to convert to string.</param>
    /// <param name="emptyCollectionMessage">
    /// The string to return if <paramref name="source" /> is <see langword="null" /> or
    /// contains no elements.
    /// </param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>
    /// The string which represent converted value of sequence or special message if
    /// <paramref name="source" /> is <see langword="null" /> or contains no elements.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="selector" /> is <see langword="null" />.
    /// </exception>
    public static string ToSingleString<TSource>(this IEnumerable<TSource>? source,
        string? emptyCollectionMessage, Func<TSource, string> selector)
    {
        return source.ToSingleString(
            emptyCollectionMessage: emptyCollectionMessage,
            separator: Strings.DefaultItemSeparator,
            selector: selector
        );
    }

    /// <summary>
    /// Invokes a transform function on each element of a sequence and transforms sequence to
    /// the string with provided separator or returns message when sequence contains no
    /// elements.
    /// </summary>
    /// <typeparam name="TSource">
    /// The type of the elements of <paramref name="source" />.
    /// </typeparam>
    /// <param name="source">A sequence of values to convert to string.</param>
    /// <param name="emptyCollectionMessage">
    /// The string to return if <paramref name="source" /> is <see langword="null" /> or
    /// contains no elements.
    /// </param>
    /// <param name="separator">
    /// The string to use as a separator. <paramref name="separator" /> is included in the
    /// returned string only if values has more than one element.
    /// </param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>
    /// The string which represent converted value of sequence or specified message if
    /// <paramref name="source" /> is <see langword="null" /> or contains no elements.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="selector" /> is <see langword="null" />.
    /// </exception>
    public static string ToSingleString<TSource>(this IEnumerable<TSource>? source,
        string? emptyCollectionMessage, string? separator, Func<TSource, string> selector)
    {
        selector.ThrowIfNull();

        return JoinItems(source, emptyCollectionMessage, separator, selector);
    }

    private static string JoinItems<TSource>(IEnumerable<TSource>? source,
        string? emptyCollectionMessage, string? separator, Func<TSource, string>? selector)
    {
        using IEnumerator<TSource>? items = source?.GetEnumerator();
        if (items is null || !items.MoveNext())
        {
            return emptyCollectionMessage ?? Strings.DefaultEmptyCollectionMessage;
        }

        string? firstText = selector is null
            ? ToStingFunction<TSource>.WithSingleQuotes(items.Current)
            : selector(items.Current);
        if (!items.MoveNext()) return firstText ?? string.Empty;

        // The handler collects the text in a pooled buffer.
        // The quotes go there directly, without one more string for each item.
        var text = new DefaultInterpolatedStringHandler(literalLength: 0, formattedCount: 0);
        separator ??= string.Empty;

        text.AppendLiteral(firstText ?? string.Empty);
        do
        {
            text.AppendLiteral(separator);
            if (selector is null)
            {
                AppendQuoted(ref text, items.Current);
            }
            else
            {
                text.AppendLiteral(selector(items.Current) ?? string.Empty);
            }
        }
        while (items.MoveNext());

        return text.ToStringAndClear();
    }

    private static void AppendQuoted<TSource>(ref DefaultInterpolatedStringHandler text, TSource item)
    {
        if (item is null) return;

        text.AppendLiteral("'");
        text.AppendLiteral(item.ToString() ?? string.Empty);
        text.AppendLiteral("'");
    }
}
