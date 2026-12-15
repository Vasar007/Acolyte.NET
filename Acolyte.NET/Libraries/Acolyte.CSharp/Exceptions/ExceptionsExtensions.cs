using System;
using System.Runtime.ExceptionServices;
using Acolyte.Assertions;

namespace Acolyte.Exceptions
{
    /// <summary>
    /// Contains extension methods to work with exceptions.
    /// </summary>
    public static class ExceptionsExtensions
    {
        /// <summary>
        /// Rethrows the original exception and preserves its dispatch information.
        /// </summary>
        /// <param name="exception">The exception to rethrow.</param>
        /// <returns>This method always throws.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="exception" /> is <see langword="null" />.
        /// </exception>
        public static Exception Rethrow(this Exception exception)
        {
            exception.ThrowIfNull(nameof(exception));

            ExceptionDispatchInfo dispatchInfo = Dispatch(exception);
            dispatchInfo.Throw();

            return exception; // An unreachable code for return value.
        }

        /// <summary>
        /// Captures the exception state for a later rethrow.
        /// </summary>
        /// <param name="exception">The exception to capture.</param>
        /// <returns>The dispatch information for the original exception.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="exception" /> is <see langword="null" />.
        /// </exception>
        public static ExceptionDispatchInfo Dispatch(this Exception exception)
        {
            exception.ThrowIfNull(nameof(exception));

            return ExceptionDispatchInfo.Capture(exception);
        }
    }
}
