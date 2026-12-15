using System;
using System.Linq;

namespace Acolyte.Numeric
{
    /// <summary>
    /// Provides a set of useful mathematic methods.
    /// </summary>
    public static class MathHelper
    {
        /// <summary>
        /// Expresses a quantity as a percentage of the total.
        /// </summary>
        /// <param name="current">The quantity to express.</param>
        /// <param name="total">The reference quantity.</param>
        /// <returns>The percentage truncated toward zero, or zero unless the total is positive.</returns>
        public static int Percent(int current, int total)
        {
            return total > 0
                ? (int) (current * 100.0 / total)
                : 0;
        }

        /// <summary>
        /// Expresses a quantity as a percentage of the total.
        /// </summary>
        /// <param name="current">The quantity to express.</param>
        /// <param name="total">The reference quantity.</param>
        /// <returns>The approximate percentage after double-precision arithmetic and truncation toward zero, or zero for a nonpositive total.</returns>
        public static long Percent(long current, long total)
        {
            return total > 0
                ? (long) (current * 100.0 / total)
                : 0;
        }

        /// <summary>
        /// Expresses a quantity as a percentage of the total.
        /// </summary>
        /// <param name="current">The quantity to express.</param>
        /// <param name="total">The reference quantity.</param>
        /// <returns>The percentage, or zero unless the total is positive.</returns>
        public static float Percent(float current, float total)
        {
            return total > 0
                ? (current * 100.0f / total)
                : 0;
        }

        /// <summary>
        /// Expresses a quantity as a percentage of the total.
        /// </summary>
        /// <param name="current">The quantity to express.</param>
        /// <param name="total">The reference quantity.</param>
        /// <returns>The percentage, or zero unless the total is positive.</returns>
        public static double Percent(double current, double total)
        {
            return total > 0
                ? (current * 100.0 / total)
                : 0;
        }

        /// <summary>
        /// Expresses a quantity as a percentage of the total.
        /// </summary>
        /// <param name="current">The quantity to express.</param>
        /// <param name="total">The reference quantity.</param>
        /// <returns>The percentage, or zero unless the total is positive.</returns>
        /// <exception cref="OverflowException">An intermediate value or the result exceeds the decimal range.</exception>
        public static decimal Percent(decimal current, decimal total)
        {
            return total > 0
                ? (current * 100.0M / total)
                : 0;
        }

        /// <summary>
        /// Tests whether all characters are Unicode numbers.
        /// </summary>
        /// <param name="str">The text to examine.</param>
        /// <returns><see langword="true"/> for an empty string or a string of numeric characters.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="str"/> is null.</exception>
        public static bool IsNumeric(string str)
        {
            // Null check for "str" parameter is provided by "Enumerable.All" method.
            return str.All(ch => char.IsNumber(ch));
        }

        /// <summary>
        /// Interpolates or extrapolates along a straight line.
        /// </summary>
        /// <param name="a">The first endpoint.</param>
        /// <param name="b">The second endpoint.</param>
        /// <param name="t">The position along the line. The method does not clamp this value.</param>
        /// <returns>The result of <c>a + t * (b - a)</c>. Widely different magnitudes can cause a loss of precision.</returns>
        public static double LinearInterpolation(double a, double b, double t)
        {
            return a + t * (b - a);
        }

        /// <summary>
        /// Rounds the base-ten logarithm up to the next integer.
        /// </summary>
        /// <param name="value">A nonnegative integer.</param>
        /// <returns>Zero for zero or one. For a power of ten, the result is its exponent.</returns>
        /// <exception cref="NotImplementedException"><paramref name="value"/> is negative.</exception>
        public static int NumberOfDigits(int value)
        {
            // TODO: calculate number of digits for negative numbers.
            if (value < 0)
            {
                throw new NotImplementedException(
                    "Cannot calculate number of digits for negative value '{value.ToString()}'."
                );
            }

            if (value == 0) return 0;

            double logOfMax = Math.Log10(value);
            int numberOfDigits = Convert.ToInt32(Math.Ceiling(logOfMax));
            return numberOfDigits;
        }

        /// <summary>
        /// Converts a floating-point number to a decimal with special handling for NaN and extreme values.
        /// </summary>
        /// <param name="number">The number to convert.</param>
        /// <returns>The converted number, zero for NaN or the nearest bound for values beyond the converted decimal limits.</returns>
        /// <exception cref="OverflowException">The rounded floating-point boundary does not fit in a decimal.</exception>
        public static decimal ToDecimalSafe(double number)
        {
            if (double.IsNaN(number))
                return 0.0M;

            if (number < (double) decimal.MinValue)
                return decimal.MinValue;

            if (number > (double) decimal.MaxValue)
                return decimal.MaxValue;

            return (decimal) number;
        }

        /// <summary>
        /// Raises positive prices below one cent to one cent.
        /// </summary>
        /// <param name="price">The price in currency units.</param>
        /// <returns>The adjusted price. Zero and negative prices stay unchanged.</returns>
        public static decimal NormalizePricing(decimal price)
        {
            if (price == 0.0m)
                return price;

            if (0.0m < price && price < 0.01m)
                return 0.01m;

            return price;
        }

        /// <summary>
        /// Tests whether a nonzero integer has one set bit.
        /// </summary>
        /// <param name="value">The integer to test.</param>
        /// <returns><see langword="true"/> for a power of two.</returns>
        public static bool IsPowerOf2(sbyte value) => value != 0 && ((value - 1) & value) == 0;
        /// <summary>
        /// Tests whether a nonzero integer has one set bit.
        /// </summary>
        /// <param name="value">The integer to test.</param>
        /// <returns><see langword="true"/> for a power of two.</returns>
        public static bool IsPowerOf2(short value) => value != 0 && ((value - 1) & value) == 0;
        /// <summary>
        /// Tests whether a nonzero integer has one set bit.
        /// </summary>
        /// <param name="value">The integer to test.</param>
        /// <returns><see langword="true"/> for a power of two or the minimum signed value in unchecked arithmetic.</returns>
        public static bool IsPowerOf2(int value) => value != 0 && ((value - 1) & value) == 0;
        /// <summary>
        /// Tests whether a nonzero integer has one set bit.
        /// </summary>
        /// <param name="value">The integer to test.</param>
        /// <returns><see langword="true"/> for a power of two or the minimum signed value in unchecked arithmetic.</returns>
        public static bool IsPowerOf2(long value) => value != 0 && ((value - 1) & value) == 0;
        /// <summary>
        /// Tests whether a nonzero integer has one set bit.
        /// </summary>
        /// <param name="value">The integer to test.</param>
        /// <returns><see langword="true"/> for a power of two.</returns>
        public static bool IsPowerOf2(byte value) => value != 0 && ((value - 1) & value) == 0;
        /// <summary>
        /// Tests whether a nonzero integer has one set bit.
        /// </summary>
        /// <param name="value">The integer to test.</param>
        /// <returns><see langword="true"/> for a power of two.</returns>
        public static bool IsPowerOf2(ushort value) => value != 0 && ((value - 1) & value) == 0;
        /// <summary>
        /// Tests whether a nonzero integer has one set bit.
        /// </summary>
        /// <param name="value">The integer to test.</param>
        /// <returns><see langword="true"/> for a power of two.</returns>
        public static bool IsPowerOf2(uint value) => value != 0 && ((value - 1) & value) == 0;
        /// <summary>
        /// Tests whether a nonzero integer has one set bit.
        /// </summary>
        /// <param name="value">The integer to test.</param>
        /// <returns><see langword="true"/> for a power of two.</returns>
        public static bool IsPowerOf2(ulong value) => value != 0 && ((value - 1) & value) == 0;
    }
}
