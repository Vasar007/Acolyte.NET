using System;
using System.Threading.Tasks;
using Acolyte.Assertions;

namespace Acolyte.Basic.Disposal
{
    /// <summary>
    /// Awaits a <see cref="ValueTask" /> callback on asynchronous disposal.
    /// </summary>
    /// <remarks>
    /// Calling <c>Dispose</c> first marks this instance as disposed and skips the asynchronous callback.
    /// </remarks>
    public sealed class AsyncDisposableActionValue : AsyncDisposable
    {
        private readonly Func<ValueTask> _onDisposeActionAsync;


        /// <summary>
        /// Registers the callback for <c>DisposeAsync</c>.
        /// </summary>
        /// <param name="onDisposeActionAsync">The callback to invoke on disposal.</param>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="onDisposeActionAsync" /> is <see langword="null" />.
        /// </exception>
        public AsyncDisposableActionValue(
            Func<ValueTask> onDisposeActionAsync)
        {
            _onDisposeActionAsync = onDisposeActionAsync.ThrowIfNull(nameof(onDisposeActionAsync));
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

        #region IAsyncDisposable Members

        /// <summary>
        /// Invokes the registered callback and awaits its completion.
        /// </summary>
        /// <returns>A value task that represents the callback.</returns>
        protected override async ValueTask DisposeInternalAsync()
        {
            await _onDisposeActionAsync();
        }

        #endregion
    }
}
