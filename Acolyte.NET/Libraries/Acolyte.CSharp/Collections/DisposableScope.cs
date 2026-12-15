using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Acolyte.Assertions;
using Acolyte.Basic.Disposal;

namespace Acolyte.Collections
{
    /// <summary>
    /// Tracks resources and disposes them in reverse order when the scope ends.
    /// </summary>
    /// <remarks>
    /// Use <see cref="ReleaseAll" /> to keep the resources alive after the scope ends.
    /// </remarks>
    public sealed class DisposableScope : Disposable
    {
        private readonly Stack<IDisposable?> _disposables;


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
            _disposables = new Stack<IDisposable?>(capacity);
        }

        /// <summary>
        /// Registers a resource for disposal.
        /// </summary>
        /// <typeparam name="T">The resource type.</typeparam>
        /// <param name="disposable">The resource to register. The scope skips <see langword="null" /> during disposal.</param>
        /// <returns>The original argument, including <see langword="null" />.</returns>
        [return: NotNullIfNotNull("disposable")]
        public T? Capture<T>(T? disposable)
            where T : IDisposable
        {
            _disposables.Push(disposable);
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
        public TCollection CaptureRange<TItem, TCollection>(TCollection disposableObjects)
            where TCollection : IEnumerable<TItem?>
            where TItem : IDisposable
        {
            disposableObjects.ThrowIfNullValue(nameof(disposableObjects));

            foreach (TItem? disposable in disposableObjects)
            {
                Capture(disposable);
            }

            return disposableObjects;
        }

        /// <summary>
        /// Removes all resources from the scope without disposing them.
        /// </summary>
        public void ReleaseAll()
        {
            _disposables.Clear();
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

            foreach (IDisposable? disposable in _disposables)
            {
                disposable.DisposeSafe();
            }
        }

        #endregion
    }
}
