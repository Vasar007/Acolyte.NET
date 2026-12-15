using System;

namespace Acolyte.Common
{
    /// <summary>
    /// Represents either a successful outcome or an error.
    /// </summary>
    /// <typeparam name="TOk">The type of the success value.</typeparam>
    /// <typeparam name="TError">The type of the error value.</typeparam>
    public readonly struct Result<TOk, TError> : IEquatable<Result<TOk, TError>>
    {
        private readonly TOk? _ok;

        private readonly TError? _error;

        /// <summary>
        /// Gets whether the result represents success, even if the success value is <see langword="null" />.
        /// </summary>
        public bool IsSuccess { get; }

        /// <summary>
        /// Gets the success value, which can be <see langword="null" />.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// The result represents an error.
        /// </exception>
        public TOk? Ok => IsSuccess
            ? _ok
            : throw new InvalidOperationException($"{nameof(Ok)} property was not active.");

        /// <summary>
        /// Gets the error value, which can be <see langword="null" />.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// The result represents success.
        /// </exception>
        public TError? Error => !IsSuccess
            ? _error
            : throw new InvalidOperationException($"{nameof(Error)} property was not active.");


        private Result(
            TOk? ok,
            TError? error,
            bool isSuccess)
        {
            _ok = ok;
            _error = error;
            IsSuccess = isSuccess;
        }

        /// <summary>
        /// Creates a successful result.
        /// </summary>
        /// <param name="ok">The success value, which can be <see langword="null" />.</param>
        public Result(
            TOk? ok)
            : this(ok, default, true)
        {
        }

        /// <summary>
        /// Creates a failed result.
        /// </summary>
        /// <param name="error">The error value, which can be <see langword="null" />.</param>
        public Result(
            TError? error)
            : this(default, error, false)
        {
        }

        #region Object Overridden Methods

        /// <inheritdoc />
        public override bool Equals(object? obj)
        {
            return obj is Result<TOk, TError> other && Equals(other);
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            return IsSuccess
                ? System.HashCode.Combine(_ok)
                : System.HashCode.Combine(_error);
        }

        #endregion

        #region IEquatable<Result<TOk, TError>> Implementation

        /// <inheritdoc />
        public bool Equals(Result<TOk, TError> other)
        {
            if (!IsSuccess.Equals(other.IsSuccess)) return false;

            if (IsSuccess)
            {
                return _ok is null
                    ? other._ok is null
                    : _ok.Equals(other._ok);
            }

            return _error is null
                ? other._error is null
                : _error.Equals(other._error);
        }

        #endregion

        /// <summary>
        /// Converts the result to its success flag.
        /// </summary>
        /// <param name="result">The result to inspect.</param>
        /// <returns><see langword="true" /> for success and <see langword="false" /> for an error.</returns>
        public static implicit operator bool(Result<TOk, TError> result)
        {
            return result.IsSuccess;
        }

        /// <summary>
        /// Determines whether two specified instances of <see cref="Result{TValue, TError}" /> are
        /// equal.
        /// </summary>
        /// <param name="left">Left hand side object to compare.</param>
        /// <param name="right">Right hand side object to compare.</param>
        /// <returns>
        /// <see langword="true" /> if values are memberwise equals; otherwise,
        /// <see langword="false" />.
        /// </returns>
        public static bool operator ==(Result<TOk, TError> left, Result<TOk, TError> right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Determines whether two specified instances of <see cref="Result{TValue, TError}" /> are
        /// not equal.
        /// </summary>
        /// <param name="left">Left hand side object to compare.</param>
        /// <param name="right">Right hand side object to compare.</param>
        /// <returns>
        /// <see langword="true" /> if values are not memberwise equals; otherwise,
        /// <see langword="false" />.
        /// </returns>
        public static bool operator !=(Result<TOk, TError> left, Result<TOk, TError> right)
        {
            return !(left == right);
        }

        /// <summary>
        /// Creates a successful result with the target error type.
        /// </summary>
        /// <param name="ok">The wrapped success value.</param>
        /// <returns>A successful result with the same value.</returns>
        public static implicit operator Result<TOk, TError>(DelayedValue<TOk> ok)
        {
            return new Result<TOk, TError>(ok.Value);
        }

        /// <summary>
        /// Creates a failed result with the target success type.
        /// </summary>
        /// <param name="error">The wrapped error value.</param>
        /// <returns>A failed result with the same error.</returns>
        public static implicit operator Result<TOk, TError>(DelayedError<TError> error)
        {
            return new Result<TOk, TError>(error.Value);
        }

        /// <summary>
        /// Returns the success value or a fallback for an error.
        /// </summary>
        /// <param name="defaultValue">The fallback to use on failure.</param>
        /// <returns>The success value, even if it is <see langword="null" />, or the fallback on failure.</returns>
        public TOk? GetValueOrDefault(TOk? defaultValue = default)
        {
            return IsSuccess
                ? _ok
                : defaultValue;
        }

        /// <summary>
        /// Returns the error value or a fallback for success.
        /// </summary>
        /// <param name="defaultException">The fallback to use on success.</param>
        /// <returns>The error value, even if it is <see langword="null" />, or the fallback on success.</returns>
        public TError? GetExceptionOrDefault(TError? defaultException = default)
        {
            return !IsSuccess
                ? _error
                : defaultException;
        }

        /// <summary>
        /// Calls the function for the active outcome.
        /// </summary>
        /// <typeparam name="TOut">The return type of both functions.</typeparam>
        /// <param name="ok">The function that receives the success value.</param>
        /// <param name="error">The function that receives the error value.</param>
        /// <returns>The result of the selected function.</returns>
        public TOut Match<TOut>(Func<TOk?, TOut> ok, Func<TError?, TOut> error)
        {
            return IsSuccess
                ? ok(_ok)
                : error(_error);
        }

        /// <summary>
        /// Runs the action for the active outcome.
        /// </summary>
        /// <param name="ok">The action that receives the success value.</param>
        /// <param name="error">The action that receives the error value.</param>
        public void Match(Action<TOk?> ok, Action<TError?> error)
        {
            if (IsSuccess)
            {
                ok(_ok);
            }
            else
            {
                error(_error);
            }
        }
    }

    /// <summary>
    /// Represents a result that needs no payload.
    /// </summary>
    public readonly struct NoneResult
    {
    }

    /// <summary>
    /// Holds a success value until the target result supplies the error type.
    /// </summary>
    /// <typeparam name="T">The type of the success value.</typeparam>
    public readonly struct DelayedValue<T>
    {
        /// <summary>
        /// Gets the success value, which can be <see langword="null" />.
        /// </summary>
        public T? Value { get; }

        /// <summary>
        /// Stores the success value for conversion to a result.
        /// </summary>
        /// <param name="value">The success value, which can be <see langword="null" />.</param>
        public DelayedValue(T? value)
        {
            Value = value;
        }
    }

    /// <summary>
    /// Holds an error value until the target result supplies the success type.
    /// </summary>
    /// <typeparam name="T">The type of the error value.</typeparam>
    public readonly struct DelayedError<T>
    {
        /// <summary>
        /// Gets the error value, which can be <see langword="null" />.
        /// </summary>
        public T? Value { get; }

        /// <summary>
        /// Stores the error value for conversion to a result.
        /// </summary>
        /// <param name="value">The error value, which can be <see langword="null" />.</param>
        public DelayedError(T? value)
        {
            Value = value;
        }
    }

    /// <summary>
    /// Creates success and error values for conversion to a result.
    /// </summary>
    public static class Result
    {
        /// <summary>
        /// Wraps a success value before the caller specifies the error type.
        /// </summary>
        /// <typeparam name="TOk">The type of the success value.</typeparam>
        /// <param name="ok">The success value, which can be <see langword="null" />.</param>
        /// <returns>A value that converts to a successful result.</returns>
        public static DelayedValue<TOk> Ok<TOk>(TOk? ok)
        {
            return new DelayedValue<TOk>(ok);
        }

        /// <summary>
        /// Wraps an error before the caller specifies the success type.
        /// </summary>
        /// <typeparam name="TError">The type of the error value.</typeparam>
        /// <param name="error">The error value, which can be <see langword="null" />.</param>
        /// <returns>A value that converts to a failed result.</returns>
        public static DelayedError<TError> Error<TError>(TError? error)
        {
            return new DelayedError<TError>(error);
        }
    }
}
