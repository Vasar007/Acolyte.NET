using System;
using System.Collections.Generic;
using Acolyte.Assertions;

namespace Acolyte.Exceptions.Handlers
{
    /// <summary>
    /// Allows to set up exception handlers when an exception is not caught.
    /// </summary>
    public static class AppDomainUnhandledExceptionManager
    {
        private static readonly List<IUnhandledExceptionHandler> Handlers = new();

        private static readonly object Lock = new();


        /// <summary>
        /// Subscribes a handler to unhandled exceptions in the current application domain.
        /// </summary>
        /// <remarks>
        /// Each call adds a subscription, even for the same handler.
        /// </remarks>
        /// <param name="handler">The handler to register.</param>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="handler" /> is <see langword="null" />.
        /// </exception>
        public static void RegisterHandler(IUnhandledExceptionHandler handler)
        {
            handler.ThrowIfNull(nameof(handler));

            lock (Lock)
            {
                Handlers.Add(handler);
                AppDomain.CurrentDomain.UnhandledException += handler.HandleUnhandledException;
            }
        }

        /// <summary>
        /// Removes one subscription if this manager registered the handler.
        /// </summary>
        /// <param name="handler">The handler to unsubscribe.</param>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="handler" /> is <see langword="null" />.
        /// </exception>
        public static void UnregisterHandler(IUnhandledExceptionHandler handler)
        {
            handler.ThrowIfNull(nameof(handler));

            lock (Lock)
            {
                if (Handlers.Remove(handler))
                {
                    AppDomain.CurrentDomain.UnhandledException -= handler.HandleUnhandledException;
                }
            }
        }

        /// <summary>
        /// Removes all subscriptions that this manager added to the current application domain.
        /// </summary>
        public static void UnregisterAllHandlers()
        {
            lock (Lock)
            {
                foreach (IUnhandledExceptionHandler handler in Handlers)
                {
                    AppDomain.CurrentDomain.UnhandledException -= handler.HandleUnhandledException;
                }

                Handlers.Clear();
            }
        }
    }
}
