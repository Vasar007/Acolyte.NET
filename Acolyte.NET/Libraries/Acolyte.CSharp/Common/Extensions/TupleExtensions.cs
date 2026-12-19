using System;
using System.Collections.Generic;
using System.Linq;

namespace Acolyte.Common
{
    /// <summary>
    /// Enumerates the elements of reference tuples in position order.
    /// </summary>
    public static class TupleExtensions
    {
        /// <summary>
        /// Reads tuple elements by index, starting at zero.
        /// </summary>
        /// <param name="tuple">The tuple to read.</param>
        /// <returns>A sequence with one value for each tuple position.</returns>
        /// <exception cref="ArgumentNullException">
        /// When enumeration starts, <paramref name="tuple" /> is <see langword="null" />.
        /// </exception>
        public static IEnumerable<object?> EnumerateTupleValues(
            this System.Runtime.CompilerServices.ITuple tuple)
        {
            ArgumentNullException.ThrowIfNull(tuple);

            int index = 0;
            while (index < tuple.Length)
            {
                yield return tuple[index++];
            }
        }

        /// <summary>
        /// Enumerates the only element of the tuple.
        /// </summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="tuple">The tuple to enumerate.</param>
        /// <returns>A sequence that contains the first element.</returns>
        /// <exception cref="ArgumentNullException">
        /// When enumeration starts, <paramref name="tuple" /> is <see langword="null" />.
        /// </exception>
        public static IEnumerable<T> ToEnumerable<T>(this Tuple<T> tuple)
        {
            ArgumentNullException.ThrowIfNull(tuple);

            yield return tuple.Item1;
        }

        /// <summary>
        /// Enumerates the 2 tuple elements as objects.
        /// </summary>
        /// <typeparam name="T1">The type of the first element.</typeparam>
        /// <typeparam name="T2">The type of the second element.</typeparam>
        /// <param name="tuple">The tuple to enumerate.</param>
        /// <returns>The elements in declaration order. Value types are boxed.</returns>
        /// <exception cref="ArgumentNullException">
        /// When enumeration starts, <paramref name="tuple" /> is <see langword="null" />.
        /// </exception>
        public static IEnumerable<object?> ToObjectEnumerable<T1, T2>(this Tuple<T1, T2> tuple)
        {
            ArgumentNullException.ThrowIfNull(tuple);

            yield return tuple.Item1;
            yield return tuple.Item2;
        }

        /// <summary>
        /// Enumerates the 2 elements of a tuple with a common element type.
        /// </summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="tuple">The tuple to enumerate.</param>
        /// <returns>The elements in declaration order.</returns>
        /// <exception cref="ArgumentNullException">
        /// When enumeration starts, <paramref name="tuple" /> is <see langword="null" />.
        /// </exception>
        public static IEnumerable<T> ToEnumerable<T>(this Tuple<T, T> tuple)
        {
            return tuple.ToObjectEnumerable().Cast<T>();
        }

        /// <summary>
        /// Enumerates the 3 tuple elements as objects.
        /// </summary>
        /// <typeparam name="T1">The type of the first element.</typeparam>
        /// <typeparam name="T2">The type of the second element.</typeparam>
        /// <typeparam name="T3">The type of the third element.</typeparam>
        /// <param name="tuple">The tuple to enumerate.</param>
        /// <returns>The elements in declaration order. Value types are boxed.</returns>
        /// <exception cref="ArgumentNullException">
        /// When enumeration starts, <paramref name="tuple" /> is <see langword="null" />.
        /// </exception>
        public static IEnumerable<object?> ToObjectEnumerable<T1, T2, T3>(this Tuple<T1, T2, T3> tuple)
        {
            ArgumentNullException.ThrowIfNull(tuple);

            yield return tuple.Item1;
            yield return tuple.Item2;
            yield return tuple.Item3;
        }

        /// <summary>
        /// Enumerates the 3 elements of a tuple with a common element type.
        /// </summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="tuple">The tuple to enumerate.</param>
        /// <returns>The elements in declaration order.</returns>
        /// <exception cref="ArgumentNullException">
        /// When enumeration starts, <paramref name="tuple" /> is <see langword="null" />.
        /// </exception>
        public static IEnumerable<T> ToEnumerable<T>(this Tuple<T, T, T> tuple)
        {
            return tuple.ToObjectEnumerable().Cast<T>();
        }

        /// <summary>
        /// Enumerates the 4 tuple elements as objects.
        /// </summary>
        /// <typeparam name="T1">The type of the first element.</typeparam>
        /// <typeparam name="T2">The type of the second element.</typeparam>
        /// <typeparam name="T3">The type of the third element.</typeparam>
        /// <typeparam name="T4">The type of the fourth element.</typeparam>
        /// <param name="tuple">The tuple to enumerate.</param>
        /// <returns>The elements in declaration order. Value types are boxed.</returns>
        /// <exception cref="ArgumentNullException">
        /// When enumeration starts, <paramref name="tuple" /> is <see langword="null" />.
        /// </exception>
        public static IEnumerable<object?> ToObjectEnumerable<T1, T2, T3, T4>(
            this Tuple<T1, T2, T3, T4> tuple)
        {
            ArgumentNullException.ThrowIfNull(tuple);

            yield return tuple.Item1;
            yield return tuple.Item2;
            yield return tuple.Item3;
            yield return tuple.Item4;
        }

        /// <summary>
        /// Enumerates the 4 elements of a tuple with a common element type.
        /// </summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="tuple">The tuple to enumerate.</param>
        /// <returns>The elements in declaration order.</returns>
        /// <exception cref="ArgumentNullException">
        /// When enumeration starts, <paramref name="tuple" /> is <see langword="null" />.
        /// </exception>
        public static IEnumerable<T> ToEnumerable<T>(this Tuple<T, T, T, T> tuple)
        {
            return tuple.ToObjectEnumerable().Cast<T>();
        }

        /// <summary>
        /// Enumerates the 5 tuple elements as objects.
        /// </summary>
        /// <typeparam name="T1">The type of the first element.</typeparam>
        /// <typeparam name="T2">The type of the second element.</typeparam>
        /// <typeparam name="T3">The type of the third element.</typeparam>
        /// <typeparam name="T4">The type of the fourth element.</typeparam>
        /// <typeparam name="T5">The type of the fifth element.</typeparam>
        /// <param name="tuple">The tuple to enumerate.</param>
        /// <returns>The elements in declaration order. Value types are boxed.</returns>
        /// <exception cref="ArgumentNullException">
        /// When enumeration starts, <paramref name="tuple" /> is <see langword="null" />.
        /// </exception>
        public static IEnumerable<object?> ToObjectEnumerable<T1, T2, T3, T4, T5>(
            this Tuple<T1, T2, T3, T4, T5> tuple)
        {
            ArgumentNullException.ThrowIfNull(tuple);

            yield return tuple.Item1;
            yield return tuple.Item2;
            yield return tuple.Item3;
            yield return tuple.Item4;
            yield return tuple.Item5;
        }

        /// <summary>
        /// Enumerates the 5 elements of a tuple with a common element type.
        /// </summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="tuple">The tuple to enumerate.</param>
        /// <returns>The elements in declaration order.</returns>
        /// <exception cref="ArgumentNullException">
        /// When enumeration starts, <paramref name="tuple" /> is <see langword="null" />.
        /// </exception>
        public static IEnumerable<T> ToEnumerable<T>(this Tuple<T, T, T, T, T> tuple)
        {
            return tuple.ToObjectEnumerable().Cast<T>();
        }

        /// <summary>
        /// Enumerates the 6 tuple elements as objects.
        /// </summary>
        /// <typeparam name="T1">The type of the first element.</typeparam>
        /// <typeparam name="T2">The type of the second element.</typeparam>
        /// <typeparam name="T3">The type of the third element.</typeparam>
        /// <typeparam name="T4">The type of the fourth element.</typeparam>
        /// <typeparam name="T5">The type of the fifth element.</typeparam>
        /// <typeparam name="T6">The type of the sixth element.</typeparam>
        /// <param name="tuple">The tuple to enumerate.</param>
        /// <returns>The elements in declaration order. Value types are boxed.</returns>
        /// <exception cref="ArgumentNullException">
        /// When enumeration starts, <paramref name="tuple" /> is <see langword="null" />.
        /// </exception>
        public static IEnumerable<object?> ToObjectEnumerable<T1, T2, T3, T4, T5, T6>(
            this Tuple<T1, T2, T3, T4, T5, T6> tuple)
        {
            ArgumentNullException.ThrowIfNull(tuple);

            yield return tuple.Item1;
            yield return tuple.Item2;
            yield return tuple.Item3;
            yield return tuple.Item4;
            yield return tuple.Item5;
            yield return tuple.Item6;
        }

        /// <summary>
        /// Enumerates the 6 elements of a tuple with a common element type.
        /// </summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="tuple">The tuple to enumerate.</param>
        /// <returns>The elements in declaration order.</returns>
        /// <exception cref="ArgumentNullException">
        /// When enumeration starts, <paramref name="tuple" /> is <see langword="null" />.
        /// </exception>
        public static IEnumerable<T> ToEnumerable<T>(this Tuple<T, T, T, T, T, T> tuple)
        {
            return tuple.ToObjectEnumerable().Cast<T>();
        }

        /// <summary>
        /// Enumerates the 7 tuple elements as objects.
        /// </summary>
        /// <typeparam name="T1">The type of the first element.</typeparam>
        /// <typeparam name="T2">The type of the second element.</typeparam>
        /// <typeparam name="T3">The type of the third element.</typeparam>
        /// <typeparam name="T4">The type of the fourth element.</typeparam>
        /// <typeparam name="T5">The type of the fifth element.</typeparam>
        /// <typeparam name="T6">The type of the sixth element.</typeparam>
        /// <typeparam name="T7">The type of the seventh element.</typeparam>
        /// <param name="tuple">The tuple to enumerate.</param>
        /// <returns>The elements in declaration order. Value types are boxed.</returns>
        /// <exception cref="ArgumentNullException">
        /// When enumeration starts, <paramref name="tuple" /> is <see langword="null" />.
        /// </exception>
        public static IEnumerable<object?> ToObjectEnumerable<T1, T2, T3, T4, T5, T6, T7>(
            this Tuple<T1, T2, T3, T4, T5, T6, T7> tuple)
        {
            ArgumentNullException.ThrowIfNull(tuple);

            yield return tuple.Item1;
            yield return tuple.Item2;
            yield return tuple.Item3;
            yield return tuple.Item4;
            yield return tuple.Item5;
            yield return tuple.Item6;
            yield return tuple.Item7;
        }

        /// <summary>
        /// Enumerates the 7 elements of a tuple with a common element type.
        /// </summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="tuple">The tuple to enumerate.</param>
        /// <returns>The elements in declaration order.</returns>
        /// <exception cref="ArgumentNullException">
        /// When enumeration starts, <paramref name="tuple" /> is <see langword="null" />.
        /// </exception>
        public static IEnumerable<T> ToEnumerable<T>(this Tuple<T, T, T, T, T, T, T> tuple)
        {
            return tuple.ToObjectEnumerable().Cast<T>();
        }
    }
}
