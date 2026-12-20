using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Acolyte.Assertions;
using Acolyte.Basic.Disposal;

namespace Acolyte.Collections
{
    /// <summary>
    /// Tracks resources and disposes them in reverse order when the scope ends.
    /// </summary>
    /// <remarks>
    /// Use <c>await using</c> for mixed resources. It prefers asynchronous cleanup for dual resources.
    /// Synchronous disposal calls <see cref="IDisposable.Dispose" /> and rejects async-only resources before cleanup.
    /// Use the scope from one thread at a time. Repeated disposal returns immediately.
    /// </remarks>
    public sealed class DisposableScope : AsyncDisposable
    {
        private List<object>? _resources;
        private bool _mayRequireAsync;
        private List<object> Resources => _resources ?? throw new ObjectDisposedException(nameof(DisposableScope));

        /// <summary>
        /// By default, the scope traces failures and continues. Set this property to rethrow a single failure
        /// or throw an <see cref="AggregateException" /> in disposal order after all cleanup attempts.
        /// </summary>
        public bool ThrowOnError { get; init; }


        /// <summary>
        /// Creates an empty scope with space for four resources.
        /// </summary>
        public DisposableScope()
            : this(capacity: 4)
        {
        }

        /// <summary>
        /// Creates an empty scope with the specified initial capacity.
        /// </summary>
        /// <param name="capacity">The initial number of resources the scope can hold without resizing.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="capacity" /> is negative.
        /// </exception>
        public DisposableScope(
            int capacity)
        {
            _resources = new List<object>(capacity);
        }

        /// <summary>
        /// Registers a resource for disposal.
        /// </summary>
        /// <typeparam name="T">The resource type.</typeparam>
        /// <param name="disposable">The resource to register. The scope skips <see langword="null" /> during disposal.</param>
        /// <returns>The original argument, including <see langword="null" />.</returns>
        /// <exception cref="ObjectDisposedException">A non-null resource arrived after disposal started.</exception>
        [return: NotNullIfNotNull("disposable")]
        public T? Capture<T>(T? disposable)
            where T : IDisposable
        {
            if (disposable is not null) Resources.Add(disposable);
            return disposable;
        }

        /// <summary>
        /// Registers an asynchronous resource. Registration itself is synchronous.
        /// </summary>
        /// <typeparam name="T">The resource type.</typeparam>
        /// <param name="disposable">The resource to register. The scope skips null values.</param>
        /// <returns>The original argument.</returns>
        /// <exception cref="ObjectDisposedException">A non-null resource arrived after disposal started.</exception>
        [return: NotNullIfNotNull(nameof(disposable))]
        public T? CaptureAsyncDisposable<T>(T? disposable)
            where T : IAsyncDisposable
        {
            if (disposable is null) return disposable;

            Resources.Add(disposable);
            if (disposable is not IDisposable) _mayRequireAsync = true;
            return disposable;
        }

        /// <summary>
        /// Registers the resources in the order that the collection yields them.
        /// </summary>
        /// <remarks>
        /// If enumeration fails, the scope retains the resources it already registered.
        /// </remarks>
        /// <typeparam name="TItem">The resource type.</typeparam>
        /// <typeparam name="TCollection">The type of the collection.</typeparam>
        /// <param name="disposableObjects">The resources to register. The scope skips <see langword="null" /> entries during disposal.</param>
        /// <returns>The original collection.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="disposableObjects" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ObjectDisposedException">A non-null resource arrived after disposal started.</exception>
        public TCollection CaptureRange<TItem, TCollection>(TCollection disposableObjects)
            where TCollection : IEnumerable<TItem?>
            where TItem : IDisposable
        {
            disposableObjects.ThrowIfNullValue();

            foreach (TItem? disposable in disposableObjects)
            {
                Capture(disposable);
            }

            return disposableObjects;
        }

        /// <summary>
        /// Transfers ownership of a resource to the caller without disposing it.
        /// </summary>
        /// <param name="disposable">The same instance passed to <see cref="Capture{T}" />.</param>
        /// <returns>
        /// <see langword="true" /> if the scope removed all registrations of this instance.
        /// Returns <see langword="false" /> for a null or unknown resource or a closed scope.
        /// </returns>
        /// <remarks>For a value type, capture and release the same boxed instance.</remarks>
        public bool TryRelease([NotNullWhen(true)] IDisposable? disposable)
        {
            return Remove(disposable);
        }

        /// <summary>
        /// Transfers an asynchronous resource to the caller without disposing it.
        /// </summary>
        /// <typeparam name="T">The resource type.</typeparam>
        /// <param name="disposable">The same instance or boxed value that the scope holds.</param>
        /// <returns>True if the scope removed all registrations of this instance.</returns>
        public bool TryRelease<T>([NotNullWhen(true)] T? disposable)
            where T : IAsyncDisposable
        {
            return Remove(disposable);
        }

        private bool Remove(object? disposable)
        {
            if (_resources is null || disposable is null) return false;

            // Compact in registration order. Do not resize the list while using the span.
            var items = CollectionsMarshal.AsSpan(_resources);
            int write = 0;
            while (write < items.Length && !ReferenceEquals(items[write], disposable)) ++write;
            if (write == items.Length) return false;

            for (int read = write + 1; read < items.Length; ++read)
            {
                if (!ReferenceEquals(items[read], disposable))
                {
                    items[write++] = items[read];
                }
            }

            _resources.RemoveRange(write, items.Length - write);
            return true;
        }

        /// <summary>
        /// Removes a resource from the scope and disposes it once.
        /// </summary>
        /// <param name="disposable">The instance to release.</param>
        /// <returns>The result of <see cref="TryRelease(IDisposable)" />.</returns>
        /// <remarks>
        /// If disposal throws, the exception reaches the caller. The scope does not retry disposal.
        /// </remarks>
        public bool TryDispose(IDisposable? disposable)
        {
            if (!TryRelease(disposable)) return false;

            disposable.Dispose();
            return true;
        }

        /// <summary>
        /// Removes a resource before awaiting its cleanup. A failure propagates without a retry.
        /// </summary>
        /// <param name="disposable">The instance to dispose.</param>
        /// <returns>True if the scope owned the resource and disposal succeeded.</returns>
        public async ValueTask<bool> TryDisposeAsync(IAsyncDisposable? disposable)
        {
            if (!TryRelease(disposable)) return false;

            await disposable.DisposeAsync().ConfigureAwait(false);
            return true;
        }

        /// <summary>
        /// Removes all resources from the scope without disposing them.
        /// </summary>
        public void ReleaseAll()
        {
            _resources?.Clear();
            _mayRequireAsync = false;
        }

        /// <summary>
        /// Removes all resources without disposing them and returns the supplied value.
        /// </summary>
        /// <typeparam name="T">The type of the return value.</typeparam>
        /// <param name="valueToReturn">The value to pass to the caller.</param>
        /// <returns>The original argument, including <see langword="null" />.</returns>
        [return: NotNullIfNotNull("valueToReturn")]
        public T? ReleaseAllAndReturn<T>(T? valueToReturn)
        {
            ReleaseAll();
            return valueToReturn;
        }

        #region IDisposable Implementation

        /// <summary>
        /// Disposes resources in reverse order and continues after a disposal failure.
        /// </summary>
        protected override void DisposeInternal()
        {
            var pending = Resources;
            if (_mayRequireAsync && pending.Exists(static item => item is not IDisposable))
            {
                // The base class marks the scope closed before this check. No cleanup has started.
                Disposed = false;
                throw new InvalidOperationException("The scope contains an async-only resource. Call DisposeAsync.");
            }

            _resources = null;
            List<Exception>? errors = null;
            for (int i = pending.Count - 1; i >= 0; --i)
            {
                try
                {
                    ((IDisposable) pending[i]).Dispose();
                }
                catch (Exception error)
                {
                    HandleFailure(pending[i], error, ref errors);
                }
            }

            ThrowFailures(errors);
        }

        /// <inheritdoc />
        protected override async ValueTask DisposeInternalAsync()
        {
            var pending = Resources;
            _resources = null;
            List<Exception>? errors = null;
            for (int i = pending.Count - 1; i >= 0; --i)
            {
                try
                {
                    if (pending[i] is IAsyncDisposable resource)
                        await resource.DisposeAsync().ConfigureAwait(false);
                    else
                        ((IDisposable) pending[i]).Dispose();
                }
                catch (Exception error)
                {
                    HandleFailure(pending[i], error, ref errors);
                }
            }

            ThrowFailures(errors);
        }

        private void HandleFailure(object item, Exception error, ref List<Exception>? errors)
        {
            if (ThrowOnError) (errors ??= []).Add(error);
            else DisposableExtensions.ReportFailure(item, error);
        }

        private static void ThrowFailures(List<Exception>? errors)
        {
            if (errors is null) return;
            if (errors.Count == 1) ExceptionDispatchInfo.Throw(errors[0]);
            throw new AggregateException(errors);
        }

        #endregion
    }
}
