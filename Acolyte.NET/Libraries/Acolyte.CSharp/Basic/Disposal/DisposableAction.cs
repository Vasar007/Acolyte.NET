using System;
using Acolyte.Assertions;

namespace Acolyte.Basic.Disposal
{
    /// <summary>
    /// Runs an action on disposal.
    /// </summary>
    public sealed class DisposableAction : Disposable
    {
        private readonly Action _onDisposeAction;


        /// <summary>
        /// Registers the callback for <c>Dispose</c>.
        /// </summary>
        /// <param name="onDisposeAction">The callback to invoke on disposal.</param>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="onDisposeAction" /> is <see langword="null" />.
        /// </exception>
        public DisposableAction(
            Action onDisposeAction)
        {
            _onDisposeAction = onDisposeAction.ThrowIfNull(nameof(onDisposeAction));
        }

        /// <summary>
        /// Marks this instance as disposed without invoking the callback.
        /// </summary>
        /// <returns><see langword="true" /> if the instance was already disposed or canceled.</returns>
        public bool Cancel()
        {
            bool wasDisposed = Disposed;
            Disposed = true;
            return wasDisposed;
        }

        #region IDisposable Members

        /// <summary>
        /// Invokes the registered disposal action.
        /// </summary>
        protected override void DisposeInternal()
        {
            _onDisposeAction();
        }

        #endregion
    }
}
