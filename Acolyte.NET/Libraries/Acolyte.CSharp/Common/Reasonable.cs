using System;
using System.Globalization;
using Acolyte.Assertions;
using Acolyte.Linq;

namespace Acolyte.Common
{
    /// <summary>
    /// Pairs a value with an explanation, independent of success or failure.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    public readonly struct Reasonable<T> : IEquatable<Reasonable<T>>, IFormattable
    {
        /// <summary>
        /// Gets the stored value, which can be <see langword="null" />.
        /// </summary>
        public T? Value { get; }

        /// <summary>
        /// Gets the value or throws if the value is missing.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// The value is <see langword="null" />.
        /// </exception>
        public T CheckedValue => Value is null
            ? throw new InvalidOperationException($"{nameof(Value)} property was null.")
            : Value;

        /// <summary>
        /// Gets the explanation associated with the value.
        /// </summary>
        public string Reason { get; }

        /// <summary>
        /// Gets the value followed by the reason in parentheses, in the current culture.
        /// </summary>
        public string FormattedString => ToString();

        /// <summary>
        /// Gets whether the value is <see langword="null" />.
        /// </summary>
        public bool IsNull => Value is null;

        /// <summary>
        /// Gets whether the instance contains a non-null value.
        /// </summary>
        public bool HasValue => !IsNull;

        /// <summary>
        /// Gets whether the value equals the default for <typeparamref name="T" />.
        /// </summary>
        public bool IsDefault => Equals(Value, default(T));


        /// <summary>
        /// Pairs a value with an explanation.
        /// </summary>
        /// <param name="value">The value to describe, which can be <see langword="null" />.</param>
        /// <param name="reason">The explanation to associate with the value.</param>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="reason" /> is <see langword="null" />.
        /// </exception>
        public Reasonable(
            T? value,
            string reason)
        {
            Value = value;
            Reason = reason.ThrowIfNull(nameof(reason));
        }

        #region Object Overridden Methods

        /// <inheritdoc />
        public override bool Equals(object? obj)
        {
            return obj is Reasonable<T> other && Equals(other);
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            return System.HashCode.Combine(Value, Reason);
        }

        /// <inheritdoc />
        public override string ToString()
        {
            return ToString(format: null, formatProvider: CultureInfo.CurrentCulture);
        }

        #endregion

        #region IEquatable<Reasonable<T>> Implementation

        /// <inheritdoc />
        public bool Equals(Reasonable<T> other)
        {
            return Equals(Reason, other.Reason)
                && Equals(Value, other.Value);
        }

        #endregion

        /// <summary>
        /// Extracts the value without its explanation.
        /// </summary>
        /// <param name="value">The pair to read.</param>
        /// <returns>The stored value, which can be <see langword="null" />.</returns>
        public static implicit operator T?(Reasonable<T> value)
        {
            return value.Value;
        }

        /// <summary>
        /// Determines whether two specified instances of <see cref="Reasonable{T}" /> are equal.
        /// </summary>
        /// <param name="left">Left hand side object to compare.</param>
        /// <param name="right">Right hand side object to compare.</param>
        /// <returns>
        /// <see langword="true" /> if values are memberwise equals; otherwise,
        /// <see langword="false" />.
        /// </returns>
        public static bool operator ==(Reasonable<T> left, Reasonable<T> right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Determines whether two specified instances of <see cref="Reasonable{T}" /> are not
        /// equal.
        /// </summary>
        /// <param name="left">Left hand side object to compare.</param>
        /// <param name="right">Right hand side object to compare.</param>
        /// <returns>
        /// <see langword="true" /> if values are not memberwise equals; otherwise,
        /// <see langword="false" />.
        /// </returns>
        public static bool operator !=(Reasonable<T> left, Reasonable<T> right)
        {
            return !(left == right);
        }

        #region IFormattable Implementation

        /// <inheritdoc />
        public string ToString(string? format, IFormatProvider? formatProvider)
        {
            switch (format)
            {
                case null: // {0}
                {
                    return string.Format(
                        formatProvider, "{0} ({1})", Value, Reason
                    );
                }

                default: // {0:xxxx}
                {
                    return string.Format(
                        formatProvider, "{0} ({1}) - Invalid format: {2}", Value, Reason, format
                    );
                }
            }
        }

        #endregion
    }

    /// <summary>
    /// Creates and combines values with explanations.
    /// </summary>
    public static class Reasonable
    {
        /// <summary>
        /// The default reason for a successful outcome.
        /// </summary>
        public const string OkReason = "Ok";

        /// <summary>
        /// Pairs a value with the standard success reason.
        /// </summary>
        /// <typeparam name="T">The type of the value.</typeparam>
        /// <param name="value">The value to describe, which can be <see langword="null" />.</param>
        /// <returns>The value with the reason <see cref="OkReason" />.</returns>
        public static Reasonable<T> Ok<T>(T? value)
        {
            return Wrap(value, OkReason);
        }

        /// <summary>
        /// Pairs a value with its explanation.
        /// </summary>
        /// <typeparam name="T">The type of the value.</typeparam>
        /// <param name="value">The value to describe, which can be <see langword="null" />.</param>
        /// <param name="reason">The explanation to associate with the value.</param>
        /// <returns>The value and the supplied reason.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="reason" /> is <see langword="null" />.
        /// </exception>
        public static Reasonable<T> Wrap<T>(T? value, string reason)
        {
            return new Reasonable<T>(value, reason);
        }

        /// <summary>
        /// Pairs a value with an explanation from a format string.
        /// </summary>
        /// <typeparam name="T">The type of the value.</typeparam>
        /// <param name="value">The value to describe, which can be <see langword="null" />.</param>
        /// <param name="reasonFormat">The composite format string for the explanation.</param>
        /// <param name="args">The format arguments. An empty or null array leaves the format string unchanged.</param>
        /// <returns>The value and its formatted reason.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="reasonFormat" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="FormatException">
        /// The supplied arguments do not match the composite format or the format is invalid.
        /// </exception>
        public static Reasonable<T> Wrap<T>(T? value, string reasonFormat, params object[] args)
        {
            return Wrap(value, FormatReason(reasonFormat, args));
        }

        /// <summary>
        /// Wraps a value type as a nullable value with a formatted explanation.
        /// </summary>
        /// <typeparam name="T">The type of the value.</typeparam>
        /// <param name="value">The value to wrap.</param>
        /// <param name="reasonFormat">The composite format string for the explanation.</param>
        /// <param name="args">The format arguments. An empty or null array leaves the format string unchanged.</param>
        /// <returns>The nullable value and its reason.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="reasonFormat" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="FormatException">
        /// The supplied arguments do not match the composite format or the format is invalid.
        /// </exception>
        public static Reasonable<T?> WrapAsNullable<T>(T value, string reasonFormat,
            params object[] args)
            where T : struct
        {
            return Wrap<T?>(value, FormatReason(reasonFormat, args));
        }

        private static string FormatReason(string reasonFormat, params object[] args)
        {
            if (args.IsNullOrEmpty())
            {
                return reasonFormat;
            }

            var formatted = new FormatString(reasonFormat, args);
            return formatted.ToString();
        }

        /// <summary>
        /// Copies a reason to a new value.
        /// </summary>
        /// <typeparam name="T1">The type of the new value.</typeparam>
        /// <typeparam name="T2">The type of the original value.</typeparam>
        /// <param name="value">The new value.</param>
        /// <param name="reasonable">The source of the reason.</param>
        /// <returns>The new value paired with the original reason.</returns>
        /// <exception cref="ArgumentNullException">
        /// The source reason is <see langword="null" />.
        /// </exception>
        public static Reasonable<T1> Wrap<T1, T2>(T1 value, Reasonable<T2> reasonable)
        {
            return Wrap(value, reasonable.Reason);
        }

        /// <summary>
        /// Combines two Boolean values with logical AND and keeps the reason for the deciding value.
        /// </summary>
        /// <param name="self">The first value and its reason.</param>
        /// <param name="other">The second value and its reason.</param>
        /// <returns>The first pair if its value is <see langword="false" />, otherwise the second pair.</returns>
        public static Reasonable<bool> And(this Reasonable<bool> self, Reasonable<bool> other)
        {
            return self.Value
                ? other
                : self;
        }

        /// <summary>
        /// Combines two Boolean values with logical AND and keeps the reason for the deciding value.
        /// </summary>
        /// <param name="self">The first value and its reason.</param>
        /// <param name="other">The function that supplies the second pair only if the first value is <see langword="true" />.</param>
        /// <returns>The first pair if its value is <see langword="false" />, otherwise the second pair.</returns>
        public static Reasonable<bool> And(this Reasonable<bool> self, Func<Reasonable<bool>> other)
        {
            return self.Value
                ? other()
                : self;
        }

        /// <summary>
        /// Combines two Boolean values with logical OR and keeps the reason for the deciding value.
        /// </summary>
        /// <param name="self">The first value and its reason.</param>
        /// <param name="other">The second value and its reason.</param>
        /// <returns>The first pair if its value is <see langword="true" />, otherwise the second pair.</returns>
        public static Reasonable<bool> Or(this Reasonable<bool> self, Reasonable<bool> other)
        {
            return self.Value
                ? self
                : other;
        }

        /// <summary>
        /// Combines two Boolean values with logical OR and keeps the reason for the deciding value.
        /// </summary>
        /// <param name="self">The first value and its reason.</param>
        /// <param name="other">The function that supplies the second pair only if the first value is <see langword="false" />.</param>
        /// <returns>The first pair if its value is <see langword="true" />, otherwise the second pair.</returns>
        public static Reasonable<bool> Or(this Reasonable<bool> self, Func<Reasonable<bool>> other)
        {
            return self.Value
                ? self
                : other();
        }

        /// <summary>
        /// Negates a Boolean value and keeps its reason.
        /// </summary>
        /// <param name="reasonable">The value and reason to use.</param>
        /// <returns>The opposite value with the original reason.</returns>
        /// <exception cref="ArgumentNullException">
        /// The source reason is <see langword="null" />.
        /// </exception>
        public static Reasonable<bool> Not(this Reasonable<bool> reasonable)
        {
            return Wrap(!reasonable.Value, reasonable.Reason);
        }

        /// <summary>
        /// Pairs a value with its explanation.
        /// </summary>
        /// <typeparam name="T">The type of the value.</typeparam>
        /// <param name="value">The value to describe, which can be <see langword="null" />.</param>
        /// <param name="reason">The explanation to associate with the value.</param>
        /// <returns>The value and the supplied reason.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="reason" /> is <see langword="null" />.
        /// </exception>
        public static Reasonable<T> Because<T>(this T? value, string reason)
        {
            return Wrap(value, reason);
        }

        /// <summary>
        /// Pairs a value with the standard success reason.
        /// </summary>
        /// <typeparam name="T">The type of the value.</typeparam>
        /// <param name="value">The value to describe, which can be <see langword="null" />.</param>
        /// <returns>The value with the reason <see cref="OkReason" />.</returns>
        public static Reasonable<T> AsReasonable<T>(this T value)
        {
            return Ok(value);
        }

        /// <summary>
        /// Transforms the value and keeps its reason.
        /// </summary>
        /// <typeparam name="TSource">The original value type.</typeparam>
        /// <typeparam name="TResult">The type of the transformed value.</typeparam>
        /// <param name="self">The original value and reason.</param>
        /// <param name="selector">The function to apply even if the value is <see langword="null" />.</param>
        /// <returns>The new value with the original reason.</returns>
        /// <exception cref="ArgumentNullException">
        /// The selector or the original reason is <see langword="null" />.
        /// </exception>
        public static Reasonable<TResult> Select<TSource, TResult>(this Reasonable<TSource> self,
            Func<TSource?, TResult> selector)
        {
            selector.ThrowIfNull(nameof(selector));

            return new Reasonable<TResult>(selector(self.Value), self.Reason);
        }
    }
}
