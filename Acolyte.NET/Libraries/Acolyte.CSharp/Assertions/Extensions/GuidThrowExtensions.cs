using System;
using System.Runtime.CompilerServices;

namespace Acolyte.Assertions
{
    public static partial class ThrowsExtensions
    {
        /// <summary>
        /// Checks if the <see cref="Guid" /> is empty.
        /// </summary>
        /// <param name="guid"><see cref="Guid" /> to check.</param>
        /// <param name="paramName">
        /// The name to report in the exception. If omitted, C# supplies the caller expression.
        /// </param>
        /// <returns>The original guid.</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="guid" /> presents empty guid.
        /// </exception>
        public static Guid ThrowIfEmpty(
            this Guid guid,
            [CallerArgumentExpression(nameof(guid))] string? paramName = null)
        {
            ArgumentOutOfRangeException.ThrowIfEqual(guid, Guid.Empty, paramName);
            return guid;
        }

        /// <summary>
        /// Returns the identifier. If it is empty, the factory returns the exception to throw.
        /// </summary>
        /// <exception cref="ArgumentNullException">
        /// The factory is null.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// The factory returns null.
        /// </exception>
        public static Guid ThrowIfEmpty<TException>(this Guid guid, Func<TException> exceptionFactory)
            where TException : Exception
        {
            ArgumentNullException.ThrowIfNull(exceptionFactory);
            if (guid == Guid.Empty)
            {
                Exception? error = exceptionFactory();
                throw error ?? new InvalidOperationException("The exception factory returned null.");
            }

            return guid;
        }

        /// <summary>
        /// Returns the identifier or reports an empty identifier with the supplied message.
        /// </summary>
        /// <exception cref="ArgumentNullException">
        /// The message is null.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// The identifier is empty.
        /// </exception>
        public static Guid ThrowIfEmptyWithCustomError(
            this Guid guid,
            string errorMessage,
            [CallerArgumentExpression(nameof(guid))] string? paramName = null)
        {
            ArgumentNullException.ThrowIfNull(errorMessage);
            if (guid == Guid.Empty) throw new ArgumentOutOfRangeException(paramName, guid, errorMessage);

            return guid;
        }
    }
}
