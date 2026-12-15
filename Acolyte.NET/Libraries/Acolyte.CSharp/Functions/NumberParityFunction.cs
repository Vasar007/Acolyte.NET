using System;
using Acolyte.Basic.Randomness;

namespace Acolyte.Functions
{
    /// <summary>
    /// Provides parity tests and filters based on even and odd numbers.
    /// </summary>
    public static class NumberParityFunction
    {
        #region Int32

        /// <summary>
        /// Tests the least significant bit.
        /// </summary>
        /// <param name="value">The integer to test.</param>
        /// <returns><see langword="true"/> if the number is even.</returns>
        public static bool IsEven(int value)
        {
            return (value & 1) == 0;
        }

        /// <summary>
        /// Keeps only even integers.
        /// </summary>
        /// <param name="value">The integer to filter.</param>
        /// <returns>The input for an even number, or <see langword="null"/> for an odd number.</returns>
        public static int? ReturnNullIfOdd(int value)
        {
            // Convert all odd values to null.
            return IsEven(value)
                ? value
                : null;
        }

        #endregion

        #region Int64

        /// <summary>
        /// Tests the least significant bit.
        /// </summary>
        /// <param name="value">The integer to test.</param>
        /// <returns><see langword="true"/> if the number is even.</returns>
        public static bool IsEven(long value)
        {
            return (value & 1) == 0;
        }

        /// <summary>
        /// Keeps only even integers.
        /// </summary>
        /// <param name="value">The integer to filter.</param>
        /// <returns>The input for an even number, or <see langword="null"/> for an odd number.</returns>
        public static long? ReturnNullIfOdd(long value)
        {
            // Convert all odd values to null.
            return IsEven(value)
                ? value
                : null;
        }

        #endregion

        #region Helpers

        /// <summary>
        /// Draws a random integer to decide whether to keep the input.
        /// </summary>
        /// <typeparam name="T">The reference type to filter.</typeparam>
        /// <param name="value">The candidate to return.</param>
        /// <returns>The input for an even draw, or <see langword="null"/> for an odd draw.</returns>
        public static T? ReturnNullValueIfRandomInt32IsOdd<T>(T value)
            where T : class
        {
            // Convert values to null if randomly created Int32 is odd.
            int mark = StaticRandom.Next();
            return IsEven(mark)
                ? value
                : null;
        }

        /// <summary>
        /// Draws a random integer to decide whether to keep the input.
        /// </summary>
        /// <typeparam name="T">The value type to filter.</typeparam>
        /// <param name="value">The candidate to return.</param>
        /// <returns>The input for an even draw, or <see langword="null"/> for an odd draw.</returns>
        public static T? ReturnNullableIfRandomInt32IsOdd<T>(T value)
            where T : struct
        {
            // Convert values to null if randomly created Int32 is odd.
            int mark = StaticRandom.Next();
            return IsEven(mark)
                ? value
                : null;
        }

        /// <inheritdoc cref="ReturnNullableIfRandomInt32IsOdd{T}(T)" />
        /// <summary>
        /// Draws a random integer to decide whether to keep the input.
        /// </summary>
        /// <typeparam name="T">The value type to filter.</typeparam>
        /// <param name="value">The candidate to return.</param>
        /// <returns>The input for an even draw, or <see langword="null"/> for an odd draw.</returns>
        [Obsolete("Use \"Acolyte.Functions.NumberParityFunction.ReturnNullableIfRandomInt32IsOdd\" instead. This method will be removed in next major version.", error: false)]
        public static T? ReturnNullIfRandomInt32IsOdd<T>(T value)
            where T : struct
        {
            // Convert values to null if randomly created Int32 is odd.
            int mark = StaticRandom.Next();
            return IsEven(mark)
                ? value
                : null;
        }

        #endregion
    }
}
