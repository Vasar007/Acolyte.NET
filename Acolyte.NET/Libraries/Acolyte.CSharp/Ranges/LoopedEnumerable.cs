using System.Collections;
using System.Collections.Generic;
using Acolyte.Assertions;

namespace Acolyte.Ranges
{
    /// <summary>
    /// Starts another pass each time a nonempty sequence ends.
    /// </summary>
    /// <typeparam name="T">The element type.</typeparam>
    public sealed class LoopedEnumerable<T> : IEnumerable<T?>
    {
        private readonly IEnumerable<T> _range;

        /// <summary>
        /// Wraps a sequence without copying its elements.
        /// </summary>
        /// <param name="range">The sequence to enumerate.</param>
        /// <exception cref="System.ArgumentNullException">The source sequence is null.</exception>
        public LoopedEnumerable(
            IEnumerable<T> range)
        {
            _range = range.ThrowIfNull(nameof(range));
        }

        #region IEnumerable<T?> Implementation

        /// <summary>
        /// Starts a new traversal.
        /// </summary>
        /// <returns>An enumerator that repeats the source until a pass is empty.</returns>
        public IEnumerator<T?> GetEnumerator()
        {
            return LoopedEnumerator.Create(_range);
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
    /// Creates repeating sequences with type inference.
    /// </summary>
    public static class LoopedEnumerable
    {
        /// <summary>
        /// Wraps a sequence for repeated traversal.
        /// </summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="range">The sequence to enumerate.</param>
        /// <returns>A sequence that ends on the first empty pass.</returns>
        /// <exception cref="System.ArgumentNullException">The source sequence is null.</exception>
        public static LoopedEnumerable<T> From<T>(
            IEnumerable<T> range)
        {
            return new LoopedEnumerable<T>(
                range: range
            );
        }
    }
}
