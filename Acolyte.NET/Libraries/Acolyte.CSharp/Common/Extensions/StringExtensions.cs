using System;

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

            int length = 0;
            bool changed = false;
            bool pendingSpace = false;
            foreach (char character in value)
            {
                if (char.IsWhiteSpace(character))
                {
                    changed |= character != ' ';
                    pendingSpace = separateWords && length > 0;
                    continue;
                }

                length += pendingSpace ? 2 : 1;
                pendingSpace = false;
            }

            if (!changed && length == value.Length)
            {
                return value;
            }

            return string.Create(length, new TextInput(value, separateWords), WriteText);
        }

        private readonly record struct TextInput(string Value, bool SeparateWords);

        private static void WriteText(Span<char> result, TextInput input)
        {
            int index = 0;
            bool pendingSpace = false;
            foreach (char character in input.Value)
            {
                if (char.IsWhiteSpace(character))
                {
                    pendingSpace = input.SeparateWords && index > 0;
                    continue;
                }

                if (pendingSpace)
                {
                    result[index++] = ' ';
                    pendingSpace = false;
                }

                result[index++] = character;
            }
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
