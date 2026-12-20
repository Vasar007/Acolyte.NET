using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Acolyte.Basic.Disposal;

namespace Acolyte.Collections
{
    /// <summary>
    /// Disposes asynchronous and synchronous resources in reverse order, one at a time.
    /// </summary>
    /// <remarks>
    /// Use <c>await using</c> and access the scope from one thread at a time.
    /// If a resource implements both interfaces, the scope calls only <see cref="IAsyncDisposable.DisposeAsync" />.
    /// </remarks>
    public sealed class AsyncDisposableScope : IAsyncDisposable
    {
        private readonly List<object> _resources = [];
        private bool _disposed;


        /// <summary>
        /// Registers an asynchronous resource.
        /// </summary>
        /// <typeparam name="T">The resource type.</typeparam>
        /// <param name="disposable">The instance to register. The scope skips null values.</param>
        /// <returns>The original argument.</returns>
        /// <exception cref="ObjectDisposedException">Disposal has started.</exception>
        [return: NotNullIfNotNull(nameof(disposable))]
        public T? Capture<T>(T? disposable)
            where T : IAsyncDisposable
        {
            return Register(disposable);
        }

        /// <summary>
        /// Registers a resource that supports synchronous disposal.
        /// </summary>
        /// <typeparam name="T">The resource type.</typeparam>
        /// <param name="disposable">The instance to register. The scope skips null values.</param>
        /// <returns>The original argument.</returns>
        /// <exception cref="ObjectDisposedException">Disposal has started.</exception>
        [return: NotNullIfNotNull(nameof(disposable))]
        public T? CaptureSync<T>(T? disposable)
            where T : IDisposable
        {
            return Register(disposable);
        }

        /// <summary>
        /// Transfers ownership of a resource to the caller without disposing it.
        /// </summary>
        /// <param name="disposable">The same instance or boxed value that the scope holds.</param>
        /// <returns>
        /// True if the scope removed all registrations of this instance.
        /// False for a null or unknown resource or after disposal starts.
        /// </returns>
        public bool TryRelease([NotNullWhen(true)] object? disposable)
        {
            if (_disposed || disposable is null) return false;

            return _resources.RemoveAll(item => ReferenceEquals(item, disposable)) != 0;
        }

        /// <summary>
        /// Awaits each cleanup and reports failures as trace warnings before continuing.
        /// </summary>
        /// <returns>
        /// The first call completes after all cleanup. Later calls complete immediately,
        /// even while the first call is still in progress.
        /// </returns>
        public async ValueTask DisposeAsync()
        {
            if (_disposed) return;
            _disposed = true;

            for (int i = _resources.Count - 1; i >= 0; --i)
            {
                if (_resources[i] is IAsyncDisposable asynchronous)
                {
                    await asynchronous.DisposeSafe().ConfigureAwait(false);
                }
                else
                {
                    ((IDisposable) _resources[i]).DisposeSafe();
                }
            }

            _resources.Clear();
        }

        [return: NotNullIfNotNull(nameof(disposable))]
        private T? Register<T>(T? disposable)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (disposable is not null) _resources.Add(disposable);
            return disposable;
        }
    }
}
