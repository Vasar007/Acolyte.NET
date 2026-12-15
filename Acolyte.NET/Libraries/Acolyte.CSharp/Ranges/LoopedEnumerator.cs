using System.Collections;
using System.Collections.Generic;
using Acolyte.Basic.Disposal;

namespace Acolyte.Ranges
{
    /// <summary>
    /// Traverses a sequence repeatedly until a pass yields no elements.
    /// </summary>
    /// <typeparam name="T">The element type.</typeparam>
    public sealed class LoopedEnumerator<T> : Disposable, IEnumerator<T?>, IEnumerator
    {
        private readonly RangeEnumerator<T> _rangeEnumerator;

        /// <summary>
        /// Gets the element from the last successful move, or the default value before the first move.
        /// </summary>
        public T? Current { get; private set; }

        object? IEnumerator.Current => Current;


        /// <summary>
        /// Starts a repeating traversal.
        /// </summary>
        /// <param name="originalRange">The sequence to enumerate.</param>
        /// <exception cref="System.ArgumentNullException">The source sequence is null.</exception>
        public LoopedEnumerator(
            IEnumerable<T> originalRange)
        {
            _rangeEnumerator = RangeEnumerator.Create(originalRange, isInfinite: true);
            Current = default;
        }

        /// <summary>
        /// Advances to the next element and restarts the source at the end.
        /// </summary>
        /// <returns><see langword="false"/> if a new pass yields no elements.</returns>
        public bool MoveNext()
        {
            if (!_rangeEnumerator.MoveNext()) return false;

            Current = _rangeEnumerator.Current;

            return true;
        }

        /// <summary>
        /// Asks the current source enumerator to return to its initial position.
        /// </summary>
        /// <exception cref="System.NotSupportedException">The source enumerator does not support a reset.</exception>
        public void Reset()
        {
            _rangeEnumerator.Reset();
        }

        #region IDisposable Implementation

        /// <summary>
        /// Releases the current source enumerator.
        /// </summary>
        protected override void DisposeInternal()
        {
            _rangeEnumerator.Dispose();
        }

        #endregion
    }

    /// <summary>
    /// Creates repeating enumerators with type inference.
    /// </summary>
    public static class LoopedEnumerator
    {
        /// <summary>
        /// Starts a repeating traversal.
        /// </summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="originalRange">The sequence to enumerate.</param>
        /// <returns>An enumerator positioned before the first element.</returns>
        /// <exception cref="System.ArgumentNullException">The source sequence is null.</exception>
        public static LoopedEnumerator<T> Create<T>(
            IEnumerable<T> originalRange)
        {
            return new LoopedEnumerator<T>(
                originalRange: originalRange
            );
        }
    }
}
