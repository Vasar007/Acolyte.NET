using System;

namespace Acolyte.Exceptions
{
    /// <summary>
    /// The exception that is thrown when failed to find object.
    /// </summary>
    public sealed class NotFoundException : Exception
    {
        /// <summary>
        /// Creates the exception.
        /// </summary>
        public NotFoundException()
        {
        }

        /// <summary>
        /// Creates the exception with description.
        /// </summary>
        /// <param name="message">The exception description.</param>
        public NotFoundException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Creates the exception with description and inner cause.
        /// </summary>
        /// <param name="message">The exception description.</param>
        /// <param name="innerException">The exception inner cause.</param>
        public NotFoundException(string message, Exception? innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// Creates the exception with description using provided object name.
        /// </summary>
        /// <param name="objectName">The object name failed to find.</param>
        /// <returns>Exception with formatted message.</returns>
        public static NotFoundException Create(string objectName)
        {
            return new NotFoundException($"Failed to find '{objectName}'.");
        }

        /// <summary>
        /// Creates the exception with description using provided object name and inner cause.
        /// </summary>
        /// <param name="objectName">The object name failed to find.</param>
        /// <param name="innerException"></param>
        /// <returns>Exception with formatted message and inner cause.</returns>
        public static NotFoundException Create(string objectName, Exception? innerException)
        {
            return new NotFoundException($"Failed to find '{objectName}'.", innerException);
        }
    }
}
