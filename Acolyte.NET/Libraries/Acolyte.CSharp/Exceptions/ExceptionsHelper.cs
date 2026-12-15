using System;
using System.Linq;
using System.Runtime.ExceptionServices;
using Acolyte.Assertions;

namespace Acolyte.Exceptions
{
    /// <summary>
    ///  Provides methods to process or transform exceptions.
    /// </summary>
    public static class ExceptionsHelper
    {
        /// <summary>
        /// Selects the first inner exception, even if the aggregate contains several.
        /// </summary>
        /// <param name="aggregateException">The aggregate exception to inspect.</param>
        /// <returns>The first inner exception, or the aggregate itself if it contains none.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="aggregateException" /> is <see langword="null" />.
        /// </exception>
        public static Exception UnwrapAggregateExceptionIfSingle(
            AggregateException aggregateException)
        {
            aggregateException.ThrowIfNull(nameof(aggregateException));

            return aggregateException.InnerExceptions.FirstOrDefault() ?? aggregateException;
        }

        /// <summary>
        /// Rethrows the first inner exception or the empty aggregate with its dispatch information.
        /// </summary>
        /// <param name="aggregateException">The aggregate exception to inspect.</param>
        /// <returns>This method always throws.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="aggregateException" /> is <see langword="null" />.
        /// </exception>
        public static Exception UnwrapAndThrow(AggregateException aggregateException)
        {
            aggregateException.ThrowIfNull(nameof(aggregateException));

            Exception firstException = UnwrapAggregateExceptionIfSingle(aggregateException);
            var dispatchInfo = ExceptionDispatchInfo.Capture(firstException);
            dispatchInfo.Throw();

            return firstException;
        }
    }
}
