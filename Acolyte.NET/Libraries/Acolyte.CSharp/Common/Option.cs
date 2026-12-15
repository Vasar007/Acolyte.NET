using System;
using System.Collections.Generic;

namespace Acolyte.Common
{
    /// <summary>
    /// Represents functional option type.
    /// </summary>
    /// <typeparam name="T">The type of underlying item value.</typeparam>
    public readonly struct Option<T> : IEquatable<Option<T>>
    {
        /// <summary>
        /// Field that hold value object reference.
        /// </summary>
        private readonly T? _value;

        /// <summary>
        /// Gets a value indicating whether the current <see cref="Option{T}" /> object has a valid
        /// value of its underlying type.
        /// </summary>
        public bool HasValue { get; }

        /// <summary>
        /// Gets the value of the current <see cref="Option{T}" /> object if it has been assigned a
        /// valid underlying value.
        /// </summary>
        /// <returns>
        /// The value of the current object if the <see cref="HasValue" /> property is
        /// <see langword="true" />.
        /// An exception is thrown if the <see cref="HasValue" /> property is
        /// <see langword="false" />.
        /// </returns>
        /// <exception cref="InvalidOperationException">
        /// <see cref="HasValue" /> property is <see langword="false" />.
        /// </exception>
        public T? Value => HasValue
            ? _value
            : throw new InvalidOperationException($"{nameof(Value)} is not active.");

        /// <summary>
        /// Initializes a new instance of the <see cref="Option{T}" /> structure to the specified
        /// value.
        /// </summary>
        /// <param name="value">A reference type.</param>
        public Option(
            T? value)
            : this()
        {
            _value = value;
            HasValue = value is not null;
        }

        /// <summary>
        /// Implicitly converts object of type <typeparamref name="T" /> to
        /// <see cref="Option{T}" />.
        /// </summary>
        /// <param name="value">A reference type to convert.</param>
        public static implicit operator Option<T>(T? value)
        {
            return new Option<T>(value);
        }

        /// <summary>
        /// Explicitly converts <see cref="Option{T}" /> to object of type
        /// <typeparamref name="T" />.
        /// </summary>
        /// <param name="option">An option value to convert.</param>
        /// <exception cref="InvalidOperationException">
        /// <see cref="HasValue" /> property is <see langword="false" />.
        /// </exception>
        public static explicit operator T?(Option<T> option)
        {
            return option.Value;
        }

        /// <summary>
        /// Implicitly converts object of type <see cref="Option{T}" /> to <see cref="bool" />.
        /// </summary>
        /// <param name="option">An option value to convert.</param>
        public static implicit operator bool(Option<T> option)
        {
            return option.HasValue;
        }

        #region Object Overridden Methods

        /// <inheritdoc />
        public override bool Equals(object? obj)
        {
            return obj is Option<T> other && Equals(other);
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            return !HasValue
               ? 0
               : System.HashCode.Combine(_value);
        }

        #endregion

        #region IEquatable<Option<T>> Implementation

        /// <inheritdoc />
        public bool Equals(Option<T> other)
        {
            if (HasValue != other.HasValue) return false;

            return !HasValue || EqualityComparer<T?>.Default.Equals(_value, other._value);
        }

        #endregion

        /// <summary>
        /// Determines whether two specified instances of <see cref="Option{T}" /> are equal.
        /// </summary>
        /// <param name="left">Left hand side object to compare.</param>
        /// <param name="right">Right hand side object to compare.</param>
        /// <returns>
        /// <see langword="true" /> if values are memberwise equals; otherwise,
        /// <see langword="false" />.
        /// </returns>
        public static bool operator ==(Option<T> left, Option<T> right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Determines whether two specified instances of <see cref="Option{T}" /> are not equal.
        /// </summary>
        /// <param name="left">Left hand side object to compare.</param>
        /// <param name="right">Right hand side object to compare.</param>
        /// <returns>
        /// <see langword="true" /> if values are not memberwise equals; otherwise,
        /// <see langword="false" /> otherwise.
        /// </returns>
        public static bool operator !=(Option<T> left, Option<T> right)
        {
            return !(left == right);
        }

        /// <summary>
        /// Creates an empty option of the target type.
        /// </summary>
        /// <param name="_">The marker for an absent value.</param>
        /// <returns>An option with <see cref="HasValue" /> set to <see langword="false" />.</returns>
        public static implicit operator Option<T>(NoneOption _)
        {
            return new Option<T>();
        }

        /// <summary>
        /// Selects a function according to the presence of a value.
        /// </summary>
        /// <typeparam name="TOut">The return type of both functions.</typeparam>
        /// <param name="some">The function to call with the stored value.</param>
        /// <param name="none">The function to call for an empty option.</param>
        /// <returns>The result of the selected function.</returns>
        public TOut Match<TOut>(Func<T?, TOut> some, Func<TOut> none)
        {
            return HasValue
                ? some(_value)
                : none();
        }

        /// <summary>
        /// Runs one action according to the presence of a value.
        /// </summary>
        /// <param name="some">The action to run with the stored value.</param>
        /// <param name="none">The action to run for an empty option.</param>
        public void Match(Action<T?> some, Action none)
        {
            if (HasValue)
            {
                some(_value);
            }
            else
            {
                none();
            }
        }

        /// <summary>
        /// Transforms the stored value and wraps the result in an option.
        /// </summary>
        /// <typeparam name="TOut">The type of the mapped value.</typeparam>
        /// <param name="map">The function to call when the option contains a value.</param>
        /// <returns>The mapped option. An empty input or a null result produces an empty option.</returns>
        public Option<TOut> Select<TOut>(Func<T?, TOut> map)
        {
            return HasValue
                ? new Option<TOut>(map(_value))
                : new Option<TOut>();
        }

        /// <summary>
        /// Maps a stored value to another option and preserves an empty option.
        /// </summary>
        /// <typeparam name="TOut">The value type of the next option.</typeparam>
        /// <param name="bind">The function that supplies the next option.</param>
        /// <returns>The option from the function, or an empty option for an empty input.</returns>
        public Option<TOut> Bind<TOut>(Func<T?, Option<TOut>> bind)
        {
            return HasValue
                ? bind(_value)
                : new Option<TOut>();
        }
    }

    /// <summary>
    /// Marks an absent value for conversion to any option type.
    /// </summary>
    public readonly struct NoneOption
    {
    }

    /// <summary>
    /// Creates options from values and supplies a marker for an empty option.
    /// </summary>
    public static class Option
    {
        /// <summary>
        /// Gets the marker for an empty option.
        /// </summary>
        public static NoneOption None { get; } = new NoneOption();

        /// <summary>
        /// Wraps a value in an option.
        /// </summary>
        /// <typeparam name="T">The type of the input.</typeparam>
        /// <param name="value">The input value, which can be <see langword="null" />.</param>
        /// <returns>An empty option for <see langword="null" />, otherwise an option that contains the input.</returns>
        public static Option<T> Some<T>(T? value)
        {
            return new Option<T>(value);
        }
    }
}
