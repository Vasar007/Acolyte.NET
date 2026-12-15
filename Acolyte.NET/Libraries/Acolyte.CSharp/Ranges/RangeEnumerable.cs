using System.Collections;
using System.Collections.Generic;
using Acolyte.Assertions;

namespace Acolyte.Ranges
{
    /// <summary>
    /// Wraps a sequence for one pass or repeated traversal.
    /// </summary>
    /// <typeparam name="T">The element type.</typeparam>
    public sealed class RangeEnumerable<T> : IEnumerable<T?>
    {
        // TODO: accept configuration instead of raw parameters.

        private readonly IEnumerable<T> _range;

        /// <summary>
        /// Gets whether each completed pass starts another pass.
        /// </summary>
        public bool IsInfinite { get; }


        /// <summary>
        /// Stores the source and the repetition rule.
        /// </summary>
        /// <param name="range">The sequence to enumerate.</param>
        /// <param name="isInfinite">Set to true to start a new pass after the last element.</param>
        /// <exception cref="System.ArgumentNullException">The source sequence is null.</exception>
        public RangeEnumerable(
            IEnumerable<T> range,
            bool isInfinite)
        {
            _range = range.ThrowIfNull(nameof(range));
            IsInfinite = isInfinite;
        }

        #region IEnumerable<T?> Implementation

        /// <summary>
        /// Starts an independent traversal of the source.
        /// </summary>
        /// <returns>A new enumerator that applies the repetition rule.</returns>
        public IEnumerator<T?> GetEnumerator()
        {
            return RangeEnumerator.Create(_range, IsInfinite);
        }

        #endregion

        #region IEnumerable Implementation

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        #endregion
    }

    /// <summary>
    /// Creates sequences with an optional repeat mode.
    /// </summary>
    public static class RangeEnumerable
    {
        /// <summary>
        /// Wraps a sequence without copying its elements.
        /// </summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="range">The sequence to enumerate.</param>
        /// <param name="isInfinite">Set to true to start a new pass after the last element.</param>
        /// <returns>A sequence that follows the specified repetition rule.</returns>
        /// <exception cref="System.ArgumentNullException">The source sequence is null.</exception>
        public static RangeEnumerable<T> From<T>(
            IEnumerable<T> range,
            bool isInfinite)
        {
            return new RangeEnumerable<T>(
                range: range,
                isInfinite: isInfinite
            );
        }
    }
}
