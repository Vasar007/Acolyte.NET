using System;
using Acolyte.Assertions;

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
        /// <param name="value">
        /// The text to read.
        /// </param>
        /// <returns>
        /// The text with no white space characters.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="value" /> is <see langword="null" />.
        /// </exception>
        public static string RemoveWhiteSpace(this string value)
        {
            return NormalizeWhiteSpace(value, separateWords: false);
        }

        /// <summary>
        /// Removes leading and trailing white space and replaces each internal run
        /// of <see cref="char.IsWhiteSpace(char)" /> characters with one space.
        /// </summary>
        /// <param name="value">
        /// The text to read.
        /// </param>
        /// <returns>
        /// The text with no white space at either end and one space in place of each internal run.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="value" /> is <see langword="null" />.
        /// </exception>
        public static string CollapseWhiteSpace(this string value)
        {
            return NormalizeWhiteSpace(value, separateWords: true);
        }

        private static string NormalizeWhiteSpace(string value, bool separateWords)
        {
            value.ThrowIfNull();

            ReadOnlySpan<char> text = value.AsSpan().Trim();
            if (text.IsEmpty)
            {
                return string.Empty;
            }

            int start = 0;
            while (start < text.Length)
            {
                char c = text[start];
                if (char.IsWhiteSpace(c) && (!separateWords || c != ' ' || char.IsWhiteSpace(text[start + 1])))
                {
                    break;
                }

                ++start;
            }

            if (start == text.Length)
            {
                return text.Length == value.Length ? value : text.ToString();
            }

            const int MaxStackChars = 256;
            Span<char> buffer = text.Length <= MaxStackChars ? stackalloc char[text.Length] : new char[text.Length];
            text[..start].CopyTo(buffer);
            int length = start;
            foreach (char character in text[start..])
            {
                if (!char.IsWhiteSpace(character))
                {
                    buffer[length++] = character;
                }
                else if (separateWords && buffer[length - 1] != ' ')
                {
                    buffer[length++] = ' ';
                }
            }

            return buffer[..length].ToString();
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
