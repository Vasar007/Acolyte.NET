using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using Acolyte.Assertions;
using Acolyte.Common;

namespace Acolyte.Linq;

public static partial class EnumerableExtensions
{
    #region MinMax Overloads Without Selector

    #region MinMax For Int32

    /// <summary>
    /// Returns the minimum and maximum values in a sequence of <see cref="int" /> values.
    /// </summary>
    /// <param name="source">
    /// A sequence of <see cref="int" /> values to determine the minimum and maximum values
    /// of.
    /// </param>
    /// <returns>The minimum and maximum values in the sequence.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// <paramref name="source" /> contains no elements.
    /// </exception>
    public static (int minValue, int maxValue) MinMax(this IEnumerable<int> source)
    {
        return MinMaxInteger(source);
    }

    /// <summary>
    /// Returns the minimum and maximum values in a sequence of nullable <see cref="int" />
    /// values.
    /// </summary>
    /// <param name="source">
    /// A sequence of nullable <see cref="int" /> values to determine the minimum and maximum
    /// values of.
    /// </param>
    /// <returns>
    /// The minimum and maximum values in the sequence.
    /// If there are no values except <see langword="null" />, both are <see langword="null" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />.
    /// </exception>
    public static (int? minValue, int? maxValue) MinMax(this IEnumerable<int?> source)
    {
        return AccumulateMinMax(source).GetOptional();
    }

    #endregion

    #region MinMax For Int64

    /// <summary>
    /// Returns the minimum and maximum values in a sequence of <see cref="long" /> values.
    /// </summary>
    /// <param name="source">
    /// A sequence of <see cref="long" /> values to determine the minimum and maximum values of.
    /// </param>
    /// <returns>The minimum and maximum values in the sequence.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// <paramref name="source" /> contains no elements.
    /// </exception>
    public static (long minValue, long maxValue) MinMax(this IEnumerable<long> source)
    {
        return MinMaxInteger(source);
    }

    /// <summary>
    /// Returns the minimum and maximum values in a sequence of nullable <see cref="long" />
    /// values.
    /// </summary>
    /// <param name="source">
    /// A sequence of nullable <see cref="long" /> values to determine the minimum and maximum
    /// values of.
    /// </param>
    /// <returns>
    /// The minimum and maximum values in the sequence.
    /// If there are no values except <see langword="null" />, both are <see langword="null" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />.
    /// </exception>
    public static (long? minValue, long? maxValue) MinMax(this IEnumerable<long?> source)
    {
        return AccumulateMinMax(source).GetOptional();
    }

    #endregion

    #region MinMax For Single

    /// <summary>
    /// Returns the minimum and maximum values in a sequence of <see cref="float" /> values.
    /// </summary>
    /// <param name="source">
    /// A sequence of <see cref="float" /> values to determine the minimum and maximum values
    /// of.
    /// </param>
    /// <returns>The minimum and maximum values in the sequence.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// <paramref name="source" /> contains no elements.
    /// </exception>
    /// <remarks>
    /// Normally NaN &lt; anything is false, as is anything &lt; NaN
    /// However, this leads to some irksome outcomes in Min and Max.
    /// If we use those semantics then Min(NaN, 5.0) is NaN, but
    /// Min(5.0, NaN) is 5.0! To fix this, we impose a total
    /// ordering where NaN is smaller/bigger than every value, including infinity.
    /// </remarks>
    public static (float minValue, float maxValue) MinMax(this IEnumerable<float> source)
    {
        return AccumulateMinMax(source).GetRequired();
    }

    /// <summary>
    /// Returns the minimum and maximum values in a sequence of nullable <see cref="float" />
    /// values.
    /// </summary>
    /// <param name="source">
    /// A sequence of nullable <see cref="float" /> values to determine the minimum and maximum
    /// values of.
    /// </param>
    /// <returns>
    /// The minimum and maximum values in the sequence.
    /// If there are no values except <see langword="null" />, both are <see langword="null" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />.
    /// </exception>
    /// <remarks>
    /// Normally NaN &lt; anything is false, as is anything &lt; NaN
    /// However, this leads to some irksome outcomes in Min and Max.
    /// If we use those semantics then Min(NaN, 5.0) is NaN, but
    /// Min(5.0, NaN) is 5.0! To fix this, we impose a total
    /// ordering where NaN is smaller/bigger than every value, including infinity.
    /// </remarks>
    public static (float? minValue, float? maxValue) MinMax(this IEnumerable<float?> source)
    {
        return AccumulateMinMax(source).GetOptional();
    }

    #endregion

    #region MinMax For Double

    /// <summary>
    /// Returns the minimum and maximum values in a sequence of <see cref="double" /> values.
    /// </summary>
    /// <param name="source">
    /// A sequence of <see cref="double" /> values to determine the minimum and maximum values
    /// of.
    /// </param>
    /// <returns>The minimum and maximum values in the sequence.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// <paramref name="source" /> contains no elements.
    /// </exception>
    /// <remarks>
    /// Normally NaN &lt; anything is false, as is anything &lt; NaN
    /// However, this leads to some irksome outcomes in Min and Max.
    /// If we use those semantics then Min(NaN, 5.0) is NaN, but
    /// Min(5.0, NaN) is 5.0! To fix this, we impose a total
    /// ordering where NaN is smaller/bigger than every value, including infinity.
    /// </remarks>
    public static (double minValue, double maxValue) MinMax(this IEnumerable<double> source)
    {
        return AccumulateMinMax(source).GetRequired();
    }

    /// <summary>
    /// Returns the minimum and maximum values in a sequence of nullable <see cref="double" />
    /// values.
    /// </summary>
    /// <param name="source">
    /// A sequence of nullable <see cref="double" /> values to determine the minimum and maximum
    /// values of.
    /// </param>
    /// <returns>
    /// The minimum and maximum values in the sequence.
    /// If there are no values except <see langword="null" />, both are <see langword="null" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />.
    /// </exception>
    /// <remarks>
    /// Normally NaN &lt; anything is false, as is anything &lt; NaN
    /// However, this leads to some irksome outcomes in Min and Max.
    /// If we use those semantics then Min(NaN, 5.0) is NaN, but
    /// Min(5.0, NaN) is 5.0! To fix this, we impose a total
    /// ordering where NaN is smaller/bigger than every value, including infinity.
    /// </remarks>
    public static (double? minValue, double? maxValue) MinMax(this IEnumerable<double?> source)
    {
        return AccumulateMinMax(source).GetOptional();
    }

    #endregion

    #region MinMax For Decimal

    /// <summary>
    /// Returns the minimum and maximum values in a sequence of <see cref="decimal" /> values.
    /// </summary>
    /// <param name="source">
    /// A sequence of <see cref="decimal" /> values to determine the minimum and maximum values
    /// of.
    /// </param>
    /// <returns>The minimum and maximum values in the sequence.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// <paramref name="source" /> contains no elements.
    /// </exception>
    public static (decimal minValue, decimal maxValue) MinMax(this IEnumerable<decimal> source)
    {
        return AccumulateMinMax(source).GetRequired();
    }

    /// <summary>
    /// Returns the minimum and maximum values in a sequence of nullable <see cref="decimal" />
    /// values.
    /// </summary>
    /// <param name="source">
    /// A sequence of nullable <see cref="decimal" /> values to determine the minimum and
    /// maximum values of.
    /// </param>
    /// <returns>
    /// The minimum and maximum values in the sequence.
    /// If there are no values except <see langword="null" />, both are <see langword="null" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />.
    /// </exception>
    public static (decimal? minValue, decimal? maxValue) MinMax(
        this IEnumerable<decimal?> source)
    {
        return AccumulateMinMax(source).GetOptional();
    }

    #endregion

    #region MinMax For Generic Types

    /// <summary>
    /// Returns the minimum and maximum values in a generic sequence with provided comparer.
    /// </summary>
    /// <typeparam name="TSource">
    /// The type of the elements of <paramref name="source" />.
    /// </typeparam>
    /// <param name="source">
    /// A sequence of values to determine the minimum and maximum values of.
    /// </param>
    /// <param name="comparer">
    /// The <see cref="IComparer{TSource}" /> implementation to use when
    /// comparing values, or <see langword="null" /> to use the default
    /// <see cref="Comparer{TSource}" /> implementation for the
    /// <typeparamref name="TSource" /> type.
    /// </param>
    /// <returns>
    /// The minimum and maximum values in the sequence.
    /// If <paramref name="source" /> contains no elements and <typeparamref name="TSource" />
    /// can be <see langword="null" />, both values are <see langword="null" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// <paramref name="source" /> contains no elements and <typeparamref name="TSource" />
    /// cannot be <see langword="null" />.
    /// </exception>
    public static (TSource? minValue, TSource? maxValue) MinMax<TSource>(
        this IEnumerable<TSource> source,
        IComparer<TSource>? comparer)
    {
        source.ThrowIfNull();
        comparer ??= Comparer<TSource>.Default;

        TSource? minValue = default;
        TSource? maxValue = default;

        // Second part of check is redundant but otherwise compiler shows warning about
        // null reference assignment of maxValue variable in the else block.
        if (minValue is null || maxValue is null)
        {
            foreach (TSource x in source)
            {
                if (x is not null && (minValue is null || comparer.Compare(x, minValue) < 0)) minValue = x;
                if (x is not null && (maxValue is null || comparer.Compare(x, maxValue) > 0)) maxValue = x;
            }

            return (minValue, maxValue);
        }
        else
        {
            bool hasValue = false;
            foreach (TSource x in source)
            {
                if (hasValue)
                {
                    if (comparer.Compare(x, minValue) < 0) minValue = x;
                    if (comparer.Compare(x, maxValue) > 0) maxValue = x;
                }
                else
                {
                    minValue = x;
                    maxValue = x;
                    hasValue = true;
                }
            }

            if (hasValue) return (minValue, maxValue);

            throw Error.NoElements();
        }
    }

    /// <summary>
    /// Returns the minimum and maximum values in a generic sequence with default comparer of
    /// type <typeparamref name="TSource" />.
    /// </summary>
    /// <typeparam name="TSource">
    /// The type of the elements of <paramref name="source" />.
    /// </typeparam>
    /// <param name="source">
    /// A sequence of values to determine the minimum and maximum values of.
    /// </param>
    /// <returns>
    /// The minimum and maximum values in the sequence.
    /// If <paramref name="source" /> contains no elements and <typeparamref name="TSource" />
    /// can be <see langword="null" />, both values are <see langword="null" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// <paramref name="source" /> contains no elements and <typeparamref name="TSource" />
    /// cannot be <see langword="null" />.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// No object in <paramref name="source" /> implements the <see cref="IComparable" /> or
    /// <see cref="IComparable{TSource}" /> interface.
    /// </exception>
    public static (TSource? minValue, TSource? maxValue) MinMax<TSource>(
        this IEnumerable<TSource> source)
    {
        return source.MinMax(Comparer<TSource>.Default);
    }

    #endregion

    #endregion

    #region MinMax Overloads With Selector

    #region MinMax For Int32

    /// <summary>
    /// Invokes a transform function on each element of a sequence and returns the minimum and
    /// maximum <see cref="int" /> values.
    /// </summary>
    /// <typeparam name="TSource">
    /// The type of the elements of <paramref name="source" />.
    /// </typeparam>
    /// <param name="source">
    /// A sequence of values to determine the minimum and maximum values of.
    /// </param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The minimum and maximum values in the sequence.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />. -or-
    /// <paramref name="selector" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// <paramref name="source" /> contains no elements.
    /// </exception>
    public static (int minValue, int maxValue) MinMax<TSource>(
        this IEnumerable<TSource> source,
        Func<TSource, int> selector)
    {
        return AccumulateMinMax(source, selector).GetRequired();
    }

    /// <summary>
    /// Invokes a transform function on each element of a sequence and returns the minimum and
    /// maximum nullable <see cref="int" /> values.
    /// </summary>
    /// <typeparam name="TSource">
    /// The type of the elements of <paramref name="source" />.
    /// </typeparam>
    /// <param name="source">
    /// A sequence of values to determine the minimum and maximum values of.
    /// </param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>
    /// The minimum and maximum values in the sequence.
    /// If there are no values except <see langword="null" />, both are <see langword="null" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />. -or-
    /// <paramref name="selector" /> is <see langword="null" />.
    /// </exception>
    public static (int? minValue, int? maxValue) MinMax<TSource>(
        this IEnumerable<TSource> source,
        Func<TSource, int?> selector)
    {
        return AccumulateMinMax(source, selector).GetOptional();
    }

    #endregion

    #region MinMax For Int64

    /// <summary>
    /// Invokes a transform function on each element of a sequence and returns the minimum and
    /// maximum <see cref="long" /> values.
    /// </summary>
    /// <typeparam name="TSource">
    /// The type of the elements of <paramref name="source" />.
    /// </typeparam>
    /// <param name="source">
    /// A sequence of values to determine the minimum and maximum values of.
    /// </param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The minimum and maximum values in the sequence.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />. -or-
    /// <paramref name="selector" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// <paramref name="source" /> contains no elements.
    /// </exception>
    public static (long minValue, long maxValue) MinMax<TSource>(
        this IEnumerable<TSource> source,
        Func<TSource, long> selector)
    {
        return AccumulateMinMax(source, selector).GetRequired();
    }

    /// <summary>
    /// Invokes a transform function on each element of a sequence and returns the minimum and
    /// maximum nullable <see cref="long" /> values.
    /// </summary>
    /// <typeparam name="TSource">
    /// The type of the elements of <paramref name="source" />.
    /// </typeparam>
    /// <param name="source">
    /// A sequence of values to determine the minimum and maximum values of.
    /// </param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>
    /// The minimum and maximum values in the sequence.
    /// If there are no values except <see langword="null" />, both are <see langword="null" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />. -or-
    /// <paramref name="selector" /> is <see langword="null" />.
    /// </exception>
    public static (long? minValue, long? maxValue) MinMax<TSource>(
        this IEnumerable<TSource> source,
        Func<TSource, long?> selector)
    {
        return AccumulateMinMax(source, selector).GetOptional();
    }

    #endregion

    #region MinMax For Single

    /// <summary>
    /// Invokes a transform function on each element of a sequence and returns the minimum and
    /// maximum <see cref="float" /> values.
    /// </summary>
    /// <typeparam name="TSource">
    /// The type of the elements of <paramref name="source" />.
    /// </typeparam>
    /// <param name="source">
    /// A sequence of values to determine the minimum and maximum values of.
    /// </param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The minimum and maximum values in the sequence.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />. -or-
    /// <paramref name="selector" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// <paramref name="source" /> contains no elements.
    /// </exception>
    /// <remarks>
    /// Normally NaN &lt; anything is false, as is anything &lt; NaN
    /// However, this leads to some irksome outcomes in Min and Max.
    /// If we use those semantics then Min(NaN, 5.0) is NaN, but
    /// Min(5.0, NaN) is 5.0! To fix this, we impose a total
    /// ordering where NaN is smaller/bigger than every value, including infinity.
    /// </remarks>
    public static (float minValue, float maxValue) MinMax<TSource>(
        this IEnumerable<TSource> source,
        Func<TSource, float> selector)
    {
        return AccumulateMinMax(source, selector).GetRequired();
    }

    /// <summary>
    /// Invokes a transform function on each element of a sequence and returns the minimum and
    /// maximum nullable <see cref="float" /> values.
    /// </summary>
    /// <typeparam name="TSource">
    /// The type of the elements of <paramref name="source" />.
    /// </typeparam>
    /// <param name="source">
    /// A sequence of values to determine the minimum and maximum values of.
    /// </param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>
    /// The minimum and maximum values in the sequence.
    /// If there are no values except <see langword="null" />, both are <see langword="null" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />. -or-
    /// <paramref name="selector" /> is <see langword="null" />.
    /// </exception>
    /// <remarks>
    /// Normally NaN &lt; anything is false, as is anything &lt; NaN
    /// However, this leads to some irksome outcomes in Min and Max.
    /// If we use those semantics then Min(NaN, 5.0) is NaN, but
    /// Min(5.0, NaN) is 5.0! To fix this, we impose a total
    /// ordering where NaN is smaller/bigger than every value, including infinity.
    /// </remarks>
    public static (float? minValue, float? maxValue) MinMax<TSource>(
        this IEnumerable<TSource> source,
        Func<TSource, float?> selector)
    {
        return AccumulateMinMax(source, selector).GetOptional();
    }

    #endregion

    #region MinMax For Double

    /// <summary>
    /// Invokes a transform function on each element of a sequence and returns the minimum and
    /// maximum <see cref="double" /> values.
    /// </summary>
    /// <typeparam name="TSource">
    /// The type of the elements of <paramref name="source" />.
    /// </typeparam>
    /// <param name="source">
    /// A sequence of values to determine the minimum and maximum values of.
    /// </param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The minimum and maximum values in the sequence.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />. -or-
    /// <paramref name="selector" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// <paramref name="source" /> contains no elements.
    /// </exception>
    /// <remarks>
    /// Normally NaN &lt; anything is false, as is anything &lt; NaN
    /// However, this leads to some irksome outcomes in Min and Max.
    /// If we use those semantics then Min(NaN, 5.0) is NaN, but
    /// Min(5.0, NaN) is 5.0! To fix this, we impose a total
    /// ordering where NaN is smaller/bigger than every value, including infinity.
    /// </remarks>
    public static (double minValue, double maxValue) MinMax<TSource>(
        this IEnumerable<TSource> source,
        Func<TSource, double> selector)
    {
        return AccumulateMinMax(source, selector).GetRequired();
    }

    /// <summary>
    /// Invokes a transform function on each element of a sequence and returns the minimum and
    /// maximum nullable <see cref="double" /> values.
    /// </summary>
    /// <typeparam name="TSource">
    /// The type of the elements of <paramref name="source" />.
    /// </typeparam>
    /// <param name="source">
    /// A sequence of values to determine the minimum and maximum values of.
    /// </param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>
    /// The minimum and maximum values in the sequence.
    /// If there are no values except <see langword="null" />, both are <see langword="null" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />. -or-
    /// <paramref name="selector" /> is <see langword="null" />.
    /// </exception>
    /// <remarks>
    /// Normally NaN &lt; anything is false, as is anything &lt; NaN
    /// However, this leads to some irksome outcomes in Min and Max.
    /// If we use those semantics then Min(NaN, 5.0) is NaN, but
    /// Min(5.0, NaN) is 5.0! To fix this, we impose a total
    /// ordering where NaN is smaller/bigger than every value, including infinity.
    /// </remarks>
    public static (double? minValue, double? maxValue) MinMax<TSource>(
        this IEnumerable<TSource> source,
        Func<TSource, double?> selector)
    {
        return AccumulateMinMax(source, selector).GetOptional();
    }

    #endregion

    #region MinMax For Decimal

    /// <summary>
    /// Invokes a transform function on each element of a sequence and returns the minimum and
    /// maximum <see cref="decimal" /> values.
    /// </summary>
    /// <typeparam name="TSource">
    /// The type of the elements of <paramref name="source" />.
    /// </typeparam>
    /// <param name="source">
    /// A sequence of values to determine the minimum and maximum values of.
    /// </param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>The minimum and maximum values in the sequence.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />. -or-
    /// <paramref name="selector" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// <paramref name="source" /> contains no elements.
    /// </exception>
    public static (decimal minValue, decimal maxValue) MinMax<TSource>(
        this IEnumerable<TSource> source,
        Func<TSource, decimal> selector)
    {
        return AccumulateMinMax(source, selector).GetRequired();
    }

    /// <summary>
    /// Invokes a transform function on each element of a sequence and returns the minimum and
    /// maximum nullable <see cref="decimal" /> values.
    /// </summary>
    /// <typeparam name="TSource">
    /// The type of the elements of <paramref name="source" />.
    /// </typeparam>
    /// <param name="source">
    /// A sequence of values to determine the minimum and maximum values of.
    /// </param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>
    /// The minimum and maximum values in the sequence.
    /// If there are no values except <see langword="null" />, both are <see langword="null" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />. -or-
    /// <paramref name="selector" /> is <see langword="null" />.
    /// </exception>
    public static (decimal? minValue, decimal? maxValue) MinMax<TSource>(
        this IEnumerable<TSource> source,
        Func<TSource, decimal?> selector)
    {
        return AccumulateMinMax(source, selector).GetOptional();
    }

    #endregion

    #region MinMax For Generic Types

    /// <summary>
    /// Invokes a transform function on each element of a generic sequence and returns the
    /// minimum and maximum resulting values with provided comparer.
    /// </summary>
    /// <typeparam name="TSource">
    /// The type of the elements of <paramref name="source"/>.
    /// </typeparam>
    /// <typeparam name="TResult">
    /// The type of the value returned by <paramref name="selector"/>.
    /// </typeparam>
    /// <param name="source">
    /// A sequence of values to determine the minimum and maximum values of.
    /// </param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <param name="comparer">
    /// The <see cref="IComparer{TResult}" /> implementation to use when
    /// comparing values, or <see langword="null" /> to use the default
    /// <see cref="Comparer{TResult}" /> implementation for the
    /// <typeparamref name="TResult" /> type.
    /// </param>
    /// <returns>
    /// The minimum and maximum values in the sequence.
    /// If <paramref name="source" /> contains no elements and <typeparamref name="TResult" />
    /// can be <see langword="null" />, both values are <see langword="null" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />. -or-
    /// <paramref name="selector" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// <paramref name="source" /> contains no elements and <typeparamref name="TResult" />
    /// cannot be <see langword="null" />.
    /// </exception>
    public static (TResult? minValue, TResult? maxValue) MinMax<TSource, TResult>(
        this IEnumerable<TSource> source,
        Func<TSource, TResult> selector,
        IComparer<TResult>? comparer)
    {
        return source
             .Select(selector)
             .MinMax(comparer);
    }

    /// <summary>
    /// Invokes a transform function on each element of a generic sequence and returns the
    /// minimum and maximum resulting values with default comparer of type
    /// <typeparamref name="TResult" />.
    /// </summary>
    /// <typeparam name="TSource">
    /// The type of the elements of <paramref name="source"/>.
    /// </typeparam>
    /// <typeparam name="TResult">
    /// The type of the value returned by <paramref name="selector"/>.
    /// </typeparam>
    /// <param name="source">
    /// A sequence of values to determine the minimum and maximum values of.
    /// </param>
    /// <param name="selector">A transform function to apply to each element.</param>
    /// <returns>
    /// The minimum and maximum values in the sequence.
    /// If <paramref name="source" /> contains no elements and <typeparamref name="TResult" />
    /// can be <see langword="null" />, both values are <see langword="null" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />. -or-
    /// <paramref name="selector" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// <paramref name="source" /> contains no elements and <typeparamref name="TResult" />
    /// cannot be <see langword="null" />.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// The values of <paramref name="selector" /> implement neither <see cref="IComparable" /> nor
    /// <see cref="IComparable{TResult}" />.
    /// </exception>
    public static (TResult? minValue, TResult? maxValue) MinMax<TSource, TResult>(
        this IEnumerable<TSource> source,
        Func<TSource, TResult> selector)
    {
        return source.MinMax(selector, Comparer<TResult>.Default);
    }

    #endregion

    #endregion

    #region MinMax By Key

    /// <summary>
    /// Retrieves minimum and maximum by key elements in a generic sequence.
    /// </summary>
    /// <typeparam name="TSource">
    /// The type of the elements of <paramref name="source" />.
    /// </typeparam>
    /// <typeparam name="TKey">Type of key item to compare.</typeparam>
    /// <param name="source">
    /// A sequence of values to determine the minimum and maximum by key elements of.
    /// </param>
    /// <param name="keySelector">Selector that transform source item to key item.</param>
    /// <param name="comparer">
    /// The <see cref="IComparer{TKey}" /> implementation to use when
    /// comparing keys, or <see langword="null" /> to use the default
    /// <see cref="Comparer{TKey}" /> implementation for the
    /// <typeparamref name="TKey" /> type.
    /// </param>
    /// <returns>
    /// The minimum and maximum by key element in sequence in the sequence.
    /// If <paramref name="source" /> contains no elements and <typeparamref name="TSource" />
    /// can be <see langword="null" />, both values are <see langword="null" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />. -or-
    /// <paramref name="keySelector" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// <paramref name="source" /> contains no elements and <typeparamref name="TSource" />
    /// cannot be <see langword="null" />.
    /// </exception>
    public static (TSource? minValue, TSource? maxValue) MinMaxBy<TSource, TKey>(
        this IEnumerable<TSource> source, Func<TSource, TKey> keySelector,
        IComparer<TKey>? comparer)
    {
        source.ThrowIfNull();
        keySelector.ThrowIfNull();
        comparer ??= Comparer<TKey>.Default;

        TSource? minValue = default;
        TSource? maxValue = default;

        using (IEnumerator<TSource> enumerator = source.GetEnumerator())
        {
            if (!enumerator.MoveNext())
            {
                if (minValue is null) return (minValue, maxValue);

                throw Error.NoElements();
            }

            minValue = maxValue = enumerator.Current;
            TKey minElementKey = keySelector(minValue);
            TKey maxElementKey = minElementKey;

            while (enumerator.MoveNext())
            {
                TSource element = enumerator.Current;
                TKey elementKey = keySelector(element);

                if (comparer.Compare(elementKey, minElementKey) < 0)
                {
                    minValue = element;
                    minElementKey = elementKey;
                }
                if (comparer.Compare(elementKey, maxElementKey) > 0)
                {
                    maxValue = element;
                    maxElementKey = elementKey;
                }
            }
        }

        return (minValue, maxValue);
    }

    /// <summary>
    /// Retrieves minimum and maximum by key elements in a generic sequence with default key
    /// comparer of type <typeparamref name="TKey" />.
    /// </summary>
    /// <typeparam name="TSource">
    /// The type of the elements of <paramref name="source" />.
    /// </typeparam>
    /// <typeparam name="TKey">Type of key item to compare.</typeparam>
    /// <param name="source">
    /// A sequence of values to determine the minimum and maximum by key elements of.
    /// </param>
    /// <param name="keySelector">Selector that transform source item to key item.</param>
    /// <returns>
    /// The minimum and maximum by key element in the sequence.
    /// If <paramref name="source" /> contains no elements and <typeparamref name="TSource" />
    /// can be <see langword="null" />, both values are <see langword="null" />.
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
    public static (TSource? minValue, TSource? maxValue) MinMaxBy<TSource, TKey>(
        this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
    {
        return source.MinMaxBy(keySelector, Comparer<TKey>.Default);
    }

    #endregion

    #region MinMax Helpers

    private static (T minValue, T maxValue) MinMaxInteger<T>(IEnumerable<T> source)
        where T : struct, INumber<T>
    {
        // LINQ compares the integers of an array or a list in vectors.
        // From this length on, two such passes take less time than one loop.
        const int MinVectorizedLength = 16;

        return source is T[] { Length: >= MinVectorizedLength } ||
               (source is List<T> { Count: >= MinVectorizedLength } && source.GetType() == typeof(List<T>))
            ? (source.Min(), source.Max())
            : AccumulateMinMax(source).GetRequired();
    }

    private static MinMaxAccumulator<T> AccumulateMinMax<T>(IEnumerable<T> source)
        where T : struct, INumber<T>
    {
        source.ThrowIfNull();

        var result = new MinMaxAccumulator<T>();
        foreach (T item in source)
        {
            result.Add(item);
        }

        return result;
    }

    private static MinMaxAccumulator<T> AccumulateMinMax<T>(IEnumerable<T?> source)
        where T : struct, INumber<T>
    {
        source.ThrowIfNull();

        var result = new MinMaxAccumulator<T>();
        foreach (T? item in source)
        {
            if (item.HasValue) result.Add(item.GetValueOrDefault());
        }

        return result;
    }

    private static MinMaxAccumulator<T> AccumulateMinMax<TSource, T>(IEnumerable<TSource> source,
        Func<TSource, T> selector)
        where T : struct, INumber<T>
    {
        source.ThrowIfNull();
        selector.ThrowIfNull();

        var result = new MinMaxAccumulator<T>();
        foreach (TSource item in source)
        {
            result.Add(selector(item));
        }

        return result;
    }

    private static MinMaxAccumulator<T> AccumulateMinMax<TSource, T>(IEnumerable<TSource> source,
        Func<TSource, T?> selector)
        where T : struct, INumber<T>
    {
        source.ThrowIfNull();
        selector.ThrowIfNull();

        var result = new MinMaxAccumulator<T>();
        foreach (TSource item in source)
        {
            T? value = selector(item);
            if (value.HasValue) result.Add(value.GetValueOrDefault());
        }

        return result;
    }

    private struct MinMaxAccumulator<T>
        where T : struct, INumber<T>
    {
        private T _minValue;
        private T _maxValue;
        private bool _hasValue;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Add(T value)
        {
            if (!_hasValue)
            {
                _minValue = value;
                _maxValue = value;
                _hasValue = true;
                return;
            }

            // Every comparison with NaN is false. Without the additional check,
            // the result depends on the position of NaN in the sequence.
            if (value < _minValue || T.IsNaN(value)) _minValue = value;
            if (value > _maxValue || T.IsNaN(value)) _maxValue = value;
        }

        public readonly (T minValue, T maxValue) GetRequired()
        {
            return _hasValue ? (_minValue, _maxValue) : throw Error.NoElements();
        }

        public readonly (T? minValue, T? maxValue) GetOptional()
        {
            return _hasValue ? (_minValue, _maxValue) : (null, null);
        }
    }

    #endregion
}
