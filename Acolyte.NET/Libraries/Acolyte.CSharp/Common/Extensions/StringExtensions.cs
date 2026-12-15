namespace Acolyte.Common
{
    /// <summary>
    /// Provides text representations for values that can be <see langword="null" />.
    /// </summary>
    public static class StringExtensions
    {
        /// <summary>
        /// Returns a string with a fallback for a missing reference.
        /// </summary>
        /// <typeparam name="T">The reference type to format.</typeparam>
        /// <param name="value">The value to display.</param>
        /// <returns>The text from <c>ToString()</c>, or <c>NULL</c> if the value or its text is <see langword="null" />.</returns>
        public static string ToStringNullSafe<T>(this T? value)
            where T : class
        {
            return value.ToStringNullSafe(defaultValue: "NULL");
        }

        /// <summary>
        /// Returns a string with a fallback for a missing reference.
        /// </summary>
        /// <typeparam name="T">The reference type to format.</typeparam>
        /// <param name="value">The value to display.</param>
        /// <param name="defaultValue">The fallback text.</param>
        /// <returns>The text from <c>ToString()</c>, or <paramref name="defaultValue" /> if the value or its text is <see langword="null" />.</returns>
        public static string ToStringNullSafe<T>(this T? value, string defaultValue)
            where T : class
        {
            return value == null
                ? defaultValue
                : value.ToString() ?? defaultValue;
        }

        /// <summary>
        /// Returns a string with a fallback for a missing value.
        /// </summary>
        /// <typeparam name="T">The value type to format.</typeparam>
        /// <param name="value">The value to display.</param>
        /// <returns>The text from <c>ToString()</c>, or <c>NULL</c> if the value or its text is <see langword="null" />.</returns>
        public static string ToStringNullSafe<T>(this T? value)
            where T : struct
        {
            return value.ToStringNullSafe(defaultValue: "NULL");
        }

        /// <summary>
        /// Returns a string with a fallback for a missing value.
        /// </summary>
        /// <typeparam name="T">The value type to format.</typeparam>
        /// <param name="value">The value to display.</param>
        /// <param name="defaultValue">The fallback text.</param>
        /// <returns>The text from <c>ToString()</c>, or <paramref name="defaultValue" /> if the value or its text is <see langword="null" />.</returns>
        public static string ToStringNullSafe<T>(this T? value, string defaultValue)
            where T : struct
        {
            return value == null
                ? defaultValue
                : value.ToString() ?? defaultValue;
        }
    }
}
