using System;
using System.Text;

namespace Acolyte.Common
{
    /// <summary>
    /// Formats values and handles white space in text.
    /// </summary>
    public static class StringExtensions
    {
        /// <summary>
        /// Removes all characters that <see cref="char.IsWhiteSpace(char)" /> recognizes.
        /// </summary>
        public static string RemoveWhiteSpace(this string value)
        {
            return NormalizeWhiteSpace(value, separateWords: false);
        }

        /// <summary>
        /// Removes leading and trailing white space and replaces each internal run
        /// of <see cref="char.IsWhiteSpace(char)" /> characters with one space.
        /// </summary>
        public static string CollapseWhiteSpace(this string value)
        {
            return NormalizeWhiteSpace(value, separateWords: true);
        }

        private static string NormalizeWhiteSpace(string value, bool separateWords)
        {
            ArgumentNullException.ThrowIfNull(value);

            var result = new StringBuilder(value.Length);
            bool pendingSpace = false;
            foreach (char character in value)
            {
                if (char.IsWhiteSpace(character))
                {
                    pendingSpace = separateWords && result.Length > 0;
                    continue;
                }

                if (pendingSpace)
                {
                    result.Append(' ');
                    pendingSpace = false;
                }

                result.Append(character);
            }

            return result.ToString();
        }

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
