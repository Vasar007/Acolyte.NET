using System;

namespace Acolyte.Numeric
{
    /// <summary>
    /// Compares numbers by their absolute difference.
    /// </summary>
    public static class DecimalExtensions
    {
        /// <summary>
        /// Compares two numbers with a strict tolerance.
        /// </summary>
        /// <param name="value">The first number.</param>
        /// <param name="otherValue">The second number.</param>
        /// <param name="tolerance">The exclusive upper bound on the absolute difference.</param>
        /// <returns><see langword="true"/> if the absolute difference is below the tolerance.</returns>
        /// <exception cref="OverflowException">The difference exceeds the decimal range.</exception>
        public static bool IsEqual(this decimal value, decimal otherValue, decimal tolerance)
        {
            return Math.Abs(value - otherValue) < tolerance;
        }

        /// <summary>
        /// Compares two numbers with an absolute tolerance of 10 to the power of −9.
        /// </summary>
        /// <param name="value">The first number.</param>
        /// <param name="otherValue">The second number.</param>
        /// <returns><see langword="true"/> if the absolute difference is strictly below that tolerance.</returns>
        /// <exception cref="OverflowException">The difference exceeds the decimal range.</exception>
        public static bool IsEqual(this decimal value, decimal otherValue)
        {
            return IsEqual(value, otherValue, tolerance: 1e-9M);
        }
    }
}
