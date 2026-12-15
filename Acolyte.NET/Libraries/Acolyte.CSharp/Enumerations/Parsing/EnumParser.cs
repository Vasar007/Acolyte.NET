using System;

namespace Acolyte.Enumerations.Parsing
{
    /// <summary>
    /// Parses names and numeric values with optional rules for case and defined constants.
    /// </summary>
    public static class EnumParser
    {
        /// <summary>
        /// Gets the default comparison rule. Names are case-sensitive.
        /// </summary>
        public static bool DefaultIgnoreCase { get; } = false;

        #region Parse

        /// <summary>
        /// Parses an enumeration value with case-sensitive names.
        /// A numeric input can represent an unnamed value.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <param name="enumValue">A name, comma-separated names or a numeric value.</param>
        /// <returns>The enumeration value.</returns>
        /// <exception cref="ArgumentOutOfRangeException">The input fails the parsing rules.</exception>
        public static TEnum Parse<TEnum>(string enumValue)
          where TEnum : struct, Enum
        {
            return Parse<TEnum>(enumValue, DefaultIgnoreCase);
        }

        /// <summary>
        /// Parses an enumeration value.
        /// A numeric input can represent an unnamed value.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <param name="enumValue">A name, comma-separated names or a numeric value.</param>
        /// <param name="ignoreCase">Set to <see langword="true"/> to ignore case in names.</param>
        /// <returns>The enumeration value.</returns>
        /// <exception cref="ArgumentOutOfRangeException">The input fails the parsing rules.</exception>
        public static TEnum Parse<TEnum>(string enumValue, bool ignoreCase)
            where TEnum : struct, Enum
        {
            if (TryParseOrDefault(enumValue, ignoreCase, out TEnum result))
            {
                return result;
            }

            throw new ArgumentOutOfRangeException(
                nameof(enumValue),
                enumValue,
                $"Cannot parse value [{enumValue}] to enum type '{typeof(TEnum).Name}'."
            );
        }

        #endregion

        #region Parse Unsafe

        /// <summary>
        /// Parses an enumeration value with case-sensitive names.
        /// </summary>
        /// <param name="enumType">The enumeration type to use at run time.</param>
        /// <param name="enumValue">A name, comma-separated names or a numeric value.</param>
        /// <returns>The boxed enumeration value.</returns>
        /// <exception cref="ArgumentNullException">The type or text is null.</exception>
        /// <exception cref="ArgumentException">The type is not an enumeration or the text is invalid.</exception>
        /// <exception cref="OverflowException">The number does not fit the underlying type.</exception>
        public static object ParseUnsafe(Type enumType, string enumValue)
        {
            return ParseUnsafe(enumType, enumValue, DefaultIgnoreCase);
        }

        /// <summary>
        /// Parses an enumeration value.
        /// </summary>
        /// <param name="enumType">The enumeration type to use at run time.</param>
        /// <param name="enumValue">A name, comma-separated names or a numeric value.</param>
        /// <param name="ignoreCase">Set to <see langword="true"/> to ignore case in names.</param>
        /// <returns>The boxed enumeration value.</returns>
        /// <exception cref="ArgumentNullException">The type or text is null.</exception>
        /// <exception cref="ArgumentException">The type is not an enumeration or the text is invalid.</exception>
        /// <exception cref="OverflowException">The number does not fit the underlying type.</exception>
        public static object ParseUnsafe(Type enumType, string enumValue, bool ignoreCase)
        {
            return Enum.Parse(enumType, enumValue, ignoreCase);
        }

        #endregion

        #region Parse Or Default

        /// <summary>
        /// Parses an enumeration value with case-sensitive names.
        /// A numeric input can represent an unnamed value.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <param name="enumValue">A name, comma-separated names or a numeric value.</param>
        /// <param name="defaultValue">The result to use if the input fails validation.</param>
        /// <returns>The parsed value on success or <paramref name="defaultValue"/> on failure.</returns>
        public static TEnum ParseOrDefault<TEnum>(string enumValue, TEnum defaultValue)
           where TEnum : struct, Enum
        {
            return ParseOrDefault(enumValue, DefaultIgnoreCase, defaultValue);
        }

        /// <summary>
        /// Parses an enumeration value.
        /// A numeric input can represent an unnamed value.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <param name="enumValue">A name, comma-separated names or a numeric value.</param>
        /// <param name="ignoreCase">Set to <see langword="true"/> to ignore case in names.</param>
        /// <returns>The parsed value on success or the zero value on failure.</returns>
        public static TEnum ParseOrDefault<TEnum>(string enumValue, bool ignoreCase)
         where TEnum : struct, Enum
        {
            return ParseOrDefault(enumValue, ignoreCase, defaultValue: default(TEnum));
        }

        /// <summary>
        /// Parses an enumeration value.
        /// A numeric input can represent an unnamed value.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <param name="enumValue">A name, comma-separated names or a numeric value.</param>
        /// <param name="ignoreCase">Set to <see langword="true"/> to ignore case in names.</param>
        /// <param name="defaultValue">The result to use if the input fails validation.</param>
        /// <returns>The parsed value on success or <paramref name="defaultValue"/> on failure.</returns>
        public static TEnum ParseOrDefault<TEnum>(string enumValue, bool ignoreCase,
            TEnum defaultValue)
            where TEnum : struct, Enum
        {
            TryParseOrDefault(enumValue, ignoreCase, defaultValue, out TEnum result);

            // "result" will be equal to default here if "enumValue" is
            // invalid enum (because of "TryParseOrDefault").
            return result;
        }

        #endregion

        #region Try Parse Or Default

        /// <summary>
        /// Tries to parse an enumeration value with case-sensitive names.
        /// A numeric input can represent an unnamed value.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <param name="enumValue">A name, comma-separated names or a numeric value.</param>
        /// <param name="defaultValue">The result to use if the input fails validation.</param>
        /// <param name="result">Receives the parsed value on success or <paramref name="defaultValue"/> on failure.</param>
        /// <returns><see langword="true"/> if the input passes the parsing rules.</returns>
        public static bool TryParseOrDefault<TEnum>(string enumValue, TEnum defaultValue,
            out TEnum result)
           where TEnum : struct, Enum
        {
            return TryParseOrDefault(enumValue, DefaultIgnoreCase, defaultValue, out result);
        }

        /// <summary>
        /// Tries to parse an enumeration value.
        /// A numeric input can represent an unnamed value.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <param name="enumValue">A name, comma-separated names or a numeric value.</param>
        /// <param name="ignoreCase">Set to <see langword="true"/> to ignore case in names.</param>
        /// <param name="result">Receives the parsed value on success or the zero value on failure.</param>
        /// <returns><see langword="true"/> if the input passes the parsing rules.</returns>
        public static bool TryParseOrDefault<TEnum>(string enumValue, bool ignoreCase,
            out TEnum result)
         where TEnum : struct, Enum
        {
            return TryParseOrDefault(enumValue, ignoreCase, defaultValue: default, out result);
        }

        /// <summary>
        /// Tries to parse an enumeration value.
        /// A numeric input can represent an unnamed value.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <param name="enumValue">A name, comma-separated names or a numeric value.</param>
        /// <param name="ignoreCase">Set to <see langword="true"/> to ignore case in names.</param>
        /// <param name="defaultValue">The result to use if the input fails validation.</param>
        /// <param name="result">Receives the parsed value on success or <paramref name="defaultValue"/> on failure.</param>
        /// <returns><see langword="true"/> if the input passes the parsing rules.</returns>
        public static bool TryParseOrDefault<TEnum>(string enumValue, bool ignoreCase,
            TEnum defaultValue, out TEnum result)
            where TEnum : struct, Enum
        {
            if (Enum.TryParse(enumValue, ignoreCase, out result)) return true;

            result = defaultValue;
            return false;
        }

        #endregion

        #region Parse Defined

        /// <summary>
        /// Parses an enumeration value with case-sensitive names.
        /// Ordinary enumerations require a named result. Flags enumerations accept unnamed bit patterns.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <param name="enumValue">A name, comma-separated names or a numeric value.</param>
        /// <returns>The enumeration value.</returns>
        /// <exception cref="ArgumentOutOfRangeException">The input fails the parsing rules.</exception>
        public static TEnum ParseDefined<TEnum>(string enumValue)
            where TEnum : struct, Enum
        {
            return ParseDefined<TEnum>(enumValue, DefaultIgnoreCase);
        }

        /// <summary>
        /// Parses an enumeration value.
        /// Ordinary enumerations require a named result. Flags enumerations accept unnamed bit patterns.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <param name="enumValue">A name, comma-separated names or a numeric value.</param>
        /// <param name="ignoreCase">Set to <see langword="true"/> to ignore case in names.</param>
        /// <returns>The enumeration value.</returns>
        /// <exception cref="ArgumentOutOfRangeException">The input fails the parsing rules.</exception>
        public static TEnum ParseDefined<TEnum>(string enumValue, bool ignoreCase)
            where TEnum : struct, Enum
        {
            if (TryParseOrDefault(enumValue, ignoreCase, out TEnum result) &&
                result.IsDefinedOrFlag())
            {
                return result;
            }

            throw new ArgumentOutOfRangeException(
                nameof(enumValue),
                enumValue,
                $"Cannot parse value [{enumValue}] to enum type '{typeof(TEnum).Name}'."
            );
        }

        #endregion

        #region Try Parse Defined

        /// <summary>
        /// Tries to parse an enumeration value with case-sensitive names.
        /// Ordinary enumerations require a named result. Flags enumerations accept unnamed bit patterns.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <param name="enumValue">A name, comma-separated names or a numeric value.</param>
        /// <param name="result">Receives the parsed value on success or the zero value on failure.</param>
        /// <returns><see langword="true"/> if the input passes the parsing rules.</returns>
        public static bool TryParseDefined<TEnum>(string enumValue, out TEnum result)
          where TEnum : struct, Enum
        {
            return TryParseDefined(enumValue, DefaultIgnoreCase, out result);
        }

        /// <summary>
        /// Tries to parse an enumeration value.
        /// Ordinary enumerations require a named result. Flags enumerations accept unnamed bit patterns.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <param name="enumValue">A name, comma-separated names or a numeric value.</param>
        /// <param name="ignoreCase">Set to <see langword="true"/> to ignore case in names.</param>
        /// <param name="result">Receives the parsed value on success or the zero value on failure.</param>
        /// <returns><see langword="true"/> if the input passes the parsing rules.</returns>
        public static bool TryParseDefined<TEnum>(string enumValue, bool ignoreCase,
            out TEnum result)
            where TEnum : struct, Enum
        {
            return TryParseDefinedOrDefault(enumValue, ignoreCase, out result);
        }

        #endregion

        #region Parse Defined Or Default

        /// <summary>
        /// Parses an enumeration value with case-sensitive names.
        /// Ordinary enumerations require a named result. Flags enumerations accept unnamed bit patterns.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <param name="enumValue">A name, comma-separated names or a numeric value.</param>
        /// <param name="defaultValue">The result to use if the input fails validation.</param>
        /// <returns>The parsed value on success or <paramref name="defaultValue"/> on failure.</returns>
        public static TEnum ParseDefinedOrDefault<TEnum>(string enumValue, TEnum defaultValue)
            where TEnum : struct, Enum
        {
            return ParseDefinedOrDefault(enumValue, DefaultIgnoreCase, defaultValue);
        }

        /// <summary>
        /// Parses an enumeration value.
        /// Ordinary enumerations require a named result. Flags enumerations accept unnamed bit patterns.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <param name="enumValue">A name, comma-separated names or a numeric value.</param>
        /// <param name="ignoreCase">Set to <see langword="true"/> to ignore case in names.</param>
        /// <returns>The parsed value on success or the zero value on failure.</returns>
        public static TEnum ParseDefinedOrDefault<TEnum>(string enumValue, bool ignoreCase)
            where TEnum : struct, Enum
        {
            return ParseDefinedOrDefault(enumValue, ignoreCase, defaultValue: default(TEnum));
        }

        /// <summary>
        /// Parses an enumeration value.
        /// Ordinary enumerations require a named result. Flags enumerations accept unnamed bit patterns.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <param name="enumValue">A name, comma-separated names or a numeric value.</param>
        /// <param name="ignoreCase">Set to <see langword="true"/> to ignore case in names.</param>
        /// <param name="defaultValue">The result to use if the input fails validation.</param>
        /// <returns>The parsed value on success or <paramref name="defaultValue"/> on failure.</returns>
        public static TEnum ParseDefinedOrDefault<TEnum>(string enumValue, bool ignoreCase,
            TEnum defaultValue)
            where TEnum : struct, Enum
        {
            if (TryParseOrDefault(enumValue, ignoreCase, defaultValue, out TEnum result) &&
                result.IsDefinedOrFlag())
            {
                return result;
            }

            return defaultValue;
        }

        #endregion

        #region Try Parse Defined Or Default

        /// <summary>
        /// Tries to parse an enumeration value with case-sensitive names.
        /// Ordinary enumerations require a named result. Flags enumerations accept unnamed bit patterns.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <param name="enumValue">A name, comma-separated names or a numeric value.</param>
        /// <param name="defaultValue">The result to use if the input fails validation.</param>
        /// <param name="result">Receives the parsed value on success or <paramref name="defaultValue"/> on failure.</param>
        /// <returns><see langword="true"/> if the input passes the parsing rules.</returns>
        public static bool TryParseDefinedOrDefault<TEnum>(string enumValue, TEnum defaultValue,
            out TEnum result)
            where TEnum : struct, Enum
        {
            return TryParseDefinedOrDefault(enumValue, DefaultIgnoreCase, defaultValue, out result);
        }

        /// <summary>
        /// Tries to parse an enumeration value.
        /// Ordinary enumerations require a named result. Flags enumerations accept unnamed bit patterns.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <param name="enumValue">A name, comma-separated names or a numeric value.</param>
        /// <param name="ignoreCase">Set to <see langword="true"/> to ignore case in names.</param>
        /// <param name="result">Receives the parsed value on success or the zero value on failure.</param>
        /// <returns><see langword="true"/> if the input passes the parsing rules.</returns>
        public static bool TryParseDefinedOrDefault<TEnum>(string enumValue, bool ignoreCase,
           out TEnum result)
            where TEnum : struct, Enum
        {
            return TryParseDefinedOrDefault(enumValue, ignoreCase, defaultValue: default, out result);
        }

        /// <summary>
        /// Tries to parse an enumeration value.
        /// Ordinary enumerations require a named result. Flags enumerations accept unnamed bit patterns.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <param name="enumValue">A name, comma-separated names or a numeric value.</param>
        /// <param name="ignoreCase">Set to <see langword="true"/> to ignore case in names.</param>
        /// <param name="defaultValue">The result to use if the input fails validation.</param>
        /// <param name="result">Receives the parsed value on success or <paramref name="defaultValue"/> on failure.</param>
        /// <returns><see langword="true"/> if the input passes the parsing rules.</returns>
        public static bool TryParseDefinedOrDefault<TEnum>(string enumValue, bool ignoreCase,
            TEnum defaultValue, out TEnum result)
            where TEnum : struct, Enum
        {
            if (TryParseOrDefault(enumValue, ignoreCase, defaultValue, out result) &&
                result.IsDefinedOrFlag())
            {
                return true;
            }

            result = defaultValue;
            return false;
        }

        #endregion
    }
}
