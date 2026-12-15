using System.Collections.Generic;
using System.Numerics;
using Acolyte.Assertions;

namespace Acolyte.Ranges
{
    /// <summary>
    /// Creates numeric sequences with a step of one.
    /// </summary>
    public static partial class RangeFactory

    {
        #region For Int32

        /// <summary>
        /// Generates a sequence from a starting value and an element count.
        /// </summary>
        /// <param name="start">The first value.</param>
        /// <param name="count">The number of elements to produce.</param>
        /// <returns>A lazy sequence of the starting value plus each zero-based index.</returns>
        /// <exception cref="System.ArgumentOutOfRangeException">The count is negative or the computed final index is outside the numeric range.</exception>
        public static IEnumerable<int> StartsWith(int start, int count)
        {
            count.ThrowIfValueIsOutOfRange(nameof(count), 0, int.MaxValue);

            var castedStart = (long) start;
            long max = castedStart + count - 1;
            max.ThrowIfValueIsOutOfRange(nameof(count), int.MinValue, int.MaxValue);

            for (int i = 0; i < count; ++i) yield return start + i;
        }

        /// <summary>
        /// Generates ascending values in steps of one.
        /// </summary>
        /// <param name="start">The first value.</param>
        /// <param name="end">The inclusive upper bound.</param>
        /// <returns>The values up to the bound, or an empty sequence if the start exceeds the bound.</returns>
        public static IEnumerable<int> For(int start, int end)
        {
            for (int item = start; item <= end; ++item)
            {
                yield return item;
                if (item == end) yield break;
            }
        }

        #endregion

        #region For Int64

        /// <summary>
        /// Generates a sequence from a starting value and an element count.
        /// </summary>
        /// <param name="start">The first value.</param>
        /// <param name="count">The number of elements to produce.</param>
        /// <returns>A lazy sequence of the starting value plus each zero-based index.</returns>
        /// <exception cref="System.ArgumentOutOfRangeException">The count is negative or the computed final index is outside the numeric range.</exception>
        public static IEnumerable<long> StartsWith(long start, int count)
        {
            count.ThrowIfValueIsOutOfRange(nameof(count), 0, int.MaxValue);

            var castedStart = new BigInteger(start);
            BigInteger max = castedStart + count - 1;
            max.ThrowIfValueIsOutOfRange(nameof(count), long.MinValue, long.MaxValue);

            for (long i = 0; i < count; ++i) yield return start + i;
        }

        /// <summary>
        /// Generates ascending values in steps of one.
        /// </summary>
        /// <param name="start">The first value.</param>
        /// <param name="end">The inclusive upper bound.</param>
        /// <returns>The values up to the bound, or an empty sequence if the start exceeds the bound.</returns>
        public static IEnumerable<long> For(long start, long end)
        {
            for (long item = start; item <= end; ++item)
            {
                yield return item;
                if (item == end) yield break;
            }
        }

        #endregion

        #region For Single

        /// <summary>
        /// Generates a sequence from a starting value and an element count.
        /// </summary>
        /// <param name="start">The first value.</param>
        /// <param name="count">The number of elements to produce.</param>
        /// <returns>A lazy sequence of the starting value plus each zero-based index.</returns>
        /// <exception cref="System.ArgumentOutOfRangeException">The count is negative or the computed final index is outside the numeric range.</exception>
        /// <exception cref="System.OverflowException">The starting value is infinite or NaN.</exception>
        public static IEnumerable<float> StartsWith(float start, int count)
        {
            count.ThrowIfValueIsOutOfRange(nameof(count), 0, int.MaxValue);

            var castedStart = new BigInteger(start);
            BigInteger max = castedStart + count - 1;
            max.ThrowIfValueIsOutOfRange(
                nameof(count), (BigInteger) float.MinValue, (BigInteger) float.MaxValue
            );

            for (int i = 0; i < count; ++i) yield return (float) ((double) start + i);
        }

        /// <summary>
        /// Generates ascending values in steps of one.
        /// Iteration stops if rounding prevents the next step.
        /// </summary>
        /// <param name="start">The first value.</param>
        /// <param name="end">The inclusive upper bound.</param>
        /// <returns>The values up to the bound, or an empty sequence if the start exceeds the bound.</returns>
        public static IEnumerable<float> For(float start, float end)
        {
            float item = start;
            while (item <= end)
            {
                yield return item;
                if (item == end) yield break;

                // Round before comparing. The x86 JIT can keep extra precision until the next yield.
                float next = (float) (item + 1);
                if (next == item) yield break;
                item = next;
            }
        }

        #endregion

        #region For Double

        /// <summary>
        /// Generates a sequence from a starting value and an element count.
        /// </summary>
        /// <param name="start">The first value.</param>
        /// <param name="count">The number of elements to produce.</param>
        /// <returns>A lazy sequence of the starting value plus each zero-based index.</returns>
        /// <exception cref="System.ArgumentOutOfRangeException">The count is negative or the computed final index is outside the numeric range.</exception>
        /// <exception cref="System.OverflowException">The starting value is infinite or NaN.</exception>
        public static IEnumerable<double> StartsWith(double start, int count)
        {
            count.ThrowIfValueIsOutOfRange(nameof(count), 0, int.MaxValue);

            var castedStart = new BigInteger(start);
            BigInteger max = castedStart + count - 1;
            max.ThrowIfValueIsOutOfRange(
                nameof(count), (BigInteger) double.MinValue, (BigInteger) double.MaxValue
            );

            for (int i = 0; i < count; ++i) yield return start + i;
        }

        /// <summary>
        /// Generates ascending values in steps of one.
        /// Iteration stops if rounding prevents the next step.
        /// </summary>
        /// <param name="start">The first value.</param>
        /// <param name="end">The inclusive upper bound.</param>
        /// <returns>The values up to the bound, or an empty sequence if the start exceeds the bound.</returns>
        public static IEnumerable<double> For(double start, double end)
        {
            double item = start;
            while (item <= end)
            {
                yield return item;
                if (item == end) yield break;

                double next = (double) (item + 1);
                if (next == item) yield break;
                item = next;
            }
        }

        #endregion

        #region For Decimal

        /// <summary>
        /// Generates a sequence from a starting value and an element count.
        /// </summary>
        /// <param name="start">The first value.</param>
        /// <param name="count">The number of elements to produce.</param>
        /// <returns>A lazy sequence of the starting value plus each zero-based index.</returns>
        /// <exception cref="System.ArgumentOutOfRangeException">The count is negative or the computed final index is outside the numeric range.</exception>
        public static IEnumerable<decimal> StartsWith(decimal start, int count)
        {
            count.ThrowIfValueIsOutOfRange(nameof(count), 0, int.MaxValue);

            var castedStart = new BigInteger(start);
            BigInteger max = castedStart + count - 1;
            max.ThrowIfValueIsOutOfRange(
                nameof(count), (BigInteger) decimal.MinValue, (BigInteger) decimal.MaxValue
            );

            for (decimal i = 0; i < count; ++i) yield return start + i;
        }

        /// <summary>
        /// Generates ascending values in steps of one.
        /// </summary>
        /// <param name="start">The first value.</param>
        /// <param name="end">The inclusive upper bound.</param>
        /// <returns>The values up to the bound, or an empty sequence if the start exceeds the bound.</returns>
        public static IEnumerable<decimal> For(decimal start, decimal end)
        {
            for (decimal item = start; item <= end; ++item)
            {
                yield return item;
                if (item == end) yield break;
            }
        }

        #endregion
    }
}
