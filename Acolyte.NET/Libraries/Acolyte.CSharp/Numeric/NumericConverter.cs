namespace Acolyte.Numeric
{
    /// <summary>
    /// Converts unsigned integers to signed integers with a fallback on overflow.
    /// </summary>
    public static class NumericConverter
    {
        /// <summary>
        /// Converts an unsigned value to a signed 32-bit integer.
        /// </summary>
        /// <param name="value">The value to convert.</param>
        /// <returns>The converted integer, or <see cref="int.MaxValue"/> on overflow.</returns>
        public static int ConvertToInt32Safe(uint value)
        {
            return ConvertToInt32Safe(value, defaultValue: int.MaxValue);
        }

        /// <summary>
        /// Converts an unsigned value to a signed 32-bit integer.
        /// </summary>
        /// <param name="value">The value to convert.</param>
        /// <param name="defaultValue">The result to use on overflow.</param>
        /// <returns>The converted integer, or <paramref name="defaultValue"/> on overflow.</returns>
        public static int ConvertToInt32Safe(uint value, int defaultValue)
        {
            return value <= int.MaxValue ? (int) value : defaultValue;
        }

        /// <summary>
        /// Converts an unsigned value to a signed 32-bit integer.
        /// </summary>
        /// <param name="value">The value to convert.</param>
        /// <returns>The converted integer, or <see cref="int.MaxValue"/> on overflow.</returns>
        public static int ConvertToInt32Safe(ulong value)
        {
            return ConvertToInt32Safe(value, defaultValue: int.MaxValue);
        }

        /// <summary>
        /// Converts an unsigned value to a signed 32-bit integer.
        /// </summary>
        /// <param name="value">The value to convert.</param>
        /// <param name="defaultValue">The result to use on overflow.</param>
        /// <returns>The converted integer, or <paramref name="defaultValue"/> on overflow.</returns>
        public static int ConvertToInt32Safe(ulong value, int defaultValue)
        {
            return value <= int.MaxValue ? (int) value : defaultValue;
        }

        /// <summary>
        /// Converts an unsigned value to a signed 64-bit integer.
        /// </summary>
        /// <param name="value">The value to convert.</param>
        /// <returns>The converted integer, or <see cref="long.MaxValue"/> on overflow.</returns>
        public static long ConvertToInt64Safe(ulong value)
        {
            return ConvertToInt64Safe(value, defaultValue: long.MaxValue);
        }

        /// <summary>
        /// Converts an unsigned value to a signed 64-bit integer.
        /// </summary>
        /// <param name="value">The value to convert.</param>
        /// <param name="defaultValue">The result to use on overflow.</param>
        /// <returns>The converted integer, or <paramref name="defaultValue"/> on overflow.</returns>
        public static long ConvertToInt64Safe(ulong value, long defaultValue)
        {
            return value <= long.MaxValue ? (long) value : defaultValue;
        }
    }
}
