using System;
using System.Collections.Generic;
using Acolyte.Assertions;

namespace Acolyte.Collections.Comparers
{
    /// <summary>
    /// Tests equality and computes hash codes with the supplied functions.
    /// </summary>
    /// <typeparam name="T">The type of object to compare.</typeparam>
    public sealed class LambdaEqualityComparer<T> : IEqualityComparer<T>
    {
        private readonly Func<T?, T?, bool> _lambdaComparer;
        private readonly Func<T, int> _lambdaHash;


        /// <summary>
        /// Creates a comparer with custom equality and hash functions.
        /// </summary>
        /// <param name="lambdaComparer">The function that tests two objects for equality, including <see langword="null" /> values.</param>
        /// <param name="lambdaHash">The function that must return the same hash code for equal objects.</param>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="lambdaComparer" /> or <paramref name="lambdaHash" /> is <see langword="null" />.
        /// </exception>
        public LambdaEqualityComparer(
            Func<T?, T?, bool> lambdaComparer,
            Func<T, int> lambdaHash)
        {
            _lambdaComparer = lambdaComparer.ThrowIfNull(nameof(lambdaComparer));
            _lambdaHash = lambdaHash.ThrowIfNull(nameof(lambdaHash));
        }

        /// <summary>
        /// Creates a comparer that uses the same hash code for every object.
        /// </summary>
        /// <remarks>
        /// All objects share one hash bucket. A lookup can require a comparison with every object.
        /// </remarks>
        /// <param name="lambdaComparer">The function that tests two objects for equality, including <see langword="null" /> values.</param>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="lambdaComparer" /> is <see langword="null" />.
        /// </exception>
        public LambdaEqualityComparer(
            Func<T?, T?, bool> lambdaComparer)
            : this(lambdaComparer, _ => 0)
        {
        }

        #region Implementation of IEqualityComparer<T>

        /// <summary>
        /// Passes both arguments to the equality function.
        /// </summary>
        /// <param name="x">The first object.</param>
        /// <param name="y">The second object.</param>
        /// <returns><see langword="true" /> if the function considers the objects equal.</returns>
        public bool Equals(T? x, T? y)
        {
            return _lambdaComparer(x, y);
        }

        /// <summary>
        /// Computes a hash code for the object.
        /// </summary>
        /// <param name="obj">The object to hash.</param>
        /// <returns>The result of the hash function, or zero if the caller supplied only an equality function.</returns>
        public int GetHashCode(T obj)
        {
            return _lambdaHash(obj);
        }

        #endregion
    }
}
