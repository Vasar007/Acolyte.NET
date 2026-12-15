using System.Collections;
using System.Collections.Generic;
using Acolyte.Assertions;
using Acolyte.Basic.Disposal;

namespace Acolyte.Ranges
{
    /// <summary>
    /// Traverses a sequence and optionally restarts it after the last element.
    /// </summary>
    /// <typeparam name="T">The element type.</typeparam>
    public sealed class RangeEnumerator<T> : Disposable, IEnumerator<T?>, IEnumerator
    {
        // TODO: optimize this enumerator for small ranges (store all values in cache).
        // TODO: accept configuration instead of raw parameters.

        private readonly IEnumerable<T> _originalRange;

        private IEnumerator<T> _originalEnumerator;

        /// <summary>
        /// Gets whether the enumerator requests another pass at the end of the source.
        /// </summary>
        public bool IsInfinite { get; }

        /// <summary>
        /// Gets the element from the last successful move, or the default value before the first move.
        /// </summary>
        public T? Current { get; private set; }

        object? IEnumerator.Current => Current;


        /// <summary>
        /// Opens the first source enumerator.
        /// </summary>
        /// <param name="originalRange">The sequence to enumerate.</param>
        /// <param name="isInfinite">Set to true to start a new pass after the last element.</param>
        /// <exception cref="System.ArgumentNullException">The source sequence is null.</exception>
        public RangeEnumerator(
            IEnumerable<T> originalRange,
            bool isInfinite)
        {
            _originalRange = originalRange.ThrowIfNull(nameof(originalRange));
            IsInfinite = isInfinite;

            _originalEnumerator = _originalRange.GetEnumerator();
            Current = default;
        }

        /// <summary>
        /// Advances to the next element. An empty pass ends even a repeating traversal.
        /// </summary>
        /// <returns><see langword="true"/> if the source supplied an element.</returns>
        public bool MoveNext()
        {
            if (!_originalEnumerator.MoveNext())
            {
                if (!IsInfinite) return false;

                _originalEnumerator.Dispose();
                _originalEnumerator = _originalRange.GetEnumerator();
                if (!_originalEnumerator.MoveNext()) return false;
            }

            Current = _originalEnumerator.Current;

            return true;
        }

        /// <summary>
        /// Asks the current source enumerator to return to its initial position.
        /// </summary>
        /// <exception cref="System.NotSupportedException">The source enumerator does not support a reset.</exception>
        public void Reset()
        {
            _originalEnumerator.Reset();
        }

        #region IDisposable Implementation

        /// <summary>
        /// Releases the current source enumerator.
        /// </summary>
        protected override void DisposeInternal()
        {
            _originalEnumerator.Dispose();
        }

        #endregion
    }


    /// <summary>
    /// Creates enumerators with an optional repeat mode.
    /// </summary>
    public static class RangeEnumerator
    {
        /// <summary>
        /// Starts a traversal with the specified repetition rule.
        /// </summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="originalRange">The sequence to enumerate.</param>
        /// <param name="isInfinite">Set to true to start a new pass after the last element.</param>
        /// <returns>An enumerator positioned before the first element.</returns>
        /// <exception cref="System.ArgumentNullException">The source sequence is null.</exception>
        public static RangeEnumerator<T> Create<T>(
            IEnumerable<T> originalRange,
            bool isInfinite)
        {
            return new RangeEnumerator<T>(
                originalRange: originalRange,
                isInfinite: isInfinite
            );
        }
    }
}
