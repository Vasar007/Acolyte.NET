using System;
using System.Collections.Generic;
using Acolyte.Assertions;

namespace Acolyte.Collections.Comparers
{
    /// <summary>
    /// Uses a function to order pairs of objects.
    /// </summary>
    /// <typeparam name="T">The type of object to compare.</typeparam>
    public sealed class LambdaComparer<T> : IComparer<T>
    {
        private readonly Func<T?, T?, int> _lambdaComparer;


        /// <summary>
        /// Creates a comparer that passes both objects to the supplied function.
        /// </summary>
        /// <param name="lambdaComparer">The function that determines the order, including the order of <see langword="null" /> values.</param>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="lambdaComparer" /> is <see langword="null" />.
        /// </exception>
        public LambdaComparer(
            Func<T?, T?, int> lambdaComparer)
        {
            _lambdaComparer = lambdaComparer.ThrowIfNull(nameof(lambdaComparer));
        }

        #region Implementation of IComparer<T>

        /// <summary>
        /// Passes both arguments to the comparison function.
        /// </summary>
        /// <param name="x">The first object.</param>
        /// <param name="y">The second object.</param>
        /// <returns>
        /// A negative number if <paramref name="x" /> comes first, zero for equal objects,
        /// or a positive number if <paramref name="y" /> comes first.
        /// </returns>
        public int Compare(T? x, T? y)
        {
            return _lambdaComparer(x, y);
        }

        #endregion
    }
}
