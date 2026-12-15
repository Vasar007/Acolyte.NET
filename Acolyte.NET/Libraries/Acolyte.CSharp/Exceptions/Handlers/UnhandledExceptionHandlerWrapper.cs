using System;
using Acolyte.Assertions;

namespace Acolyte.Exceptions.Handlers
{
    /// <summary>
    /// Adapts an unhandled exception delegate to the handler interface.
    /// </summary>
    public sealed class UnhandledExceptionHandlerWrapper : IUnhandledExceptionHandler
    {
        private readonly UnhandledExceptionEventHandler _handler;


        /// <summary>
        /// Stores the delegate that receives unhandled exception events.
        /// </summary>
        /// <param name="handler">The event handler to invoke.</param>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="handler" /> is <see langword="null" />.
        /// </exception>
        public UnhandledExceptionHandlerWrapper(
            UnhandledExceptionEventHandler handler)
        {
            _handler = handler.ThrowIfNull(nameof(handler));
        }

        #region IUnhandledExceptionHandler Implementation

        /// <inheritdoc />
        public void HandleUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            _handler(sender, e);
        }

        #endregion
    }
}
