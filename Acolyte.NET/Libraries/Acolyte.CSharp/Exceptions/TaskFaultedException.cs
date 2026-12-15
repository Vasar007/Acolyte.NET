using System;

namespace Acolyte.Exceptions
{
    /// <summary>
    /// The exception that is thrown when processing method encounters task in faulted state.
    /// </summary>
    public sealed class TaskFaultedException : Exception
    {
        /// <summary>
        /// Creates the exception.
        /// </summary>
        public TaskFaultedException()
        {
        }

        /// <summary>
        /// Creates the exception with description.
        /// </summary>
        /// <param name="message">The exception description.</param>
        public TaskFaultedException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Creates the exception with description and inner cause.
        /// </summary>
        /// <param name="message">The exception description.</param>
        /// <param name="innerException">The exception inner cause.</param>
        public TaskFaultedException(string message, Exception? innerException)
            : base(message, innerException)
        {
        }
    }
}
