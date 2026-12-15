using System;
using System.Collections.Generic;
using System.Linq;

namespace Acolyte.Common
{
    /// <summary>
    /// Enumerates the elements of value tuples in position order.
    /// </summary>
    public static class ValueTupleExtensions
    {
        /// <summary>
        /// Enumerates the only element of the tuple.
        /// </summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="tuple">The tuple to enumerate.</param>
        /// <returns>A sequence that contains the first element.</returns>
        public static IEnumerable<T> ToEnumerable<T>(this ValueTuple<T> tuple)
        {
            yield return tuple.Item1;
        }

        /// <summary>
        /// Enumerates the 2 tuple elements as objects.
        /// </summary>
        /// <typeparam name="T1">The type of the first element.</typeparam>
        /// <typeparam name="T2">The type of the second element.</typeparam>
        /// <param name="tuple">The tuple to enumerate.</param>
        /// <returns>The elements in declaration order. Value types are boxed.</returns>
        public static IEnumerable<object?> ToObjectEnumerable<T1, T2>(this ValueTuple<T1, T2> tuple)
        {
            yield return tuple.Item1;
            yield return tuple.Item2;
        }

        /// <summary>
        /// Enumerates the 2 elements of a tuple with a common element type.
        /// </summary>
        /// <typeparam name="T">The element type.</typeparam>
        /// <param name="tuple">The tuple to enumerate.</param>
        /// <returns>The elements in declaration order.</returns>
        public static IEnumerable<T> ToEnumerable<T>(this ValueTuple<T, T> tuple)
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
        public static IEnumerable<object?> ToObjectEnumerable<T1, T2, T3>(
            this ValueTuple<T1, T2, T3> tuple)
        {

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
        public static IEnumerable<T> ToEnumerable<T>(this ValueTuple<T, T, T> tuple)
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
        public static IEnumerable<object?> ToObjectEnumerable<T1, T2, T3, T4>(
            this ValueTuple<T1, T2, T3, T4> tuple)
        {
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
        public static IEnumerable<T> ToEnumerable<T>(this ValueTuple<T, T, T, T> tuple)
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
        public static IEnumerable<object?> ToObjectEnumerable<T1, T2, T3, T4, T5>(
            this ValueTuple<T1, T2, T3, T4, T5> tuple)
        {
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
        public static IEnumerable<T> ToEnumerable<T>(this ValueTuple<T, T, T, T, T> tuple)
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
        public static IEnumerable<object?> ToObjectEnumerable<T1, T2, T3, T4, T5, T6>(
            this ValueTuple<T1, T2, T3, T4, T5, T6> tuple)
        {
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
        public static IEnumerable<T> ToEnumerable<T>(this ValueTuple<T, T, T, T, T, T> tuple)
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
        public static IEnumerable<object?> ToObjectEnumerable<T1, T2, T3, T4, T5, T6, T7>(
            this ValueTuple<T1, T2, T3, T4, T5, T6, T7> tuple)
        {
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
        public static IEnumerable<T> ToEnumerable<T>(this ValueTuple<T, T, T, T, T, T, T> tuple)
        {
            return tuple.ToObjectEnumerable().Cast<T>();
        }
    }
}
