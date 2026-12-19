using System;
using System.Diagnostics.CodeAnalysis;

namespace Acolyte.Common.Monads
{
    /// <summary>
    /// Provides a set of monadic functions (simplify to use functional style in C#).
    /// </summary>
    public static class MonadExtensions
    {
        // We cannot merge methods for class? and Nullable<struct> because
        // this lead to changing signature of delegates that passes in methods.
        // I.g. user call some method and specify source Nullable<struct> delegate for value type
        // value, not for Nullable<struct> and expect that delegate will be called only when
        // source has value.

        #region With

        /// <summary>
        /// If the reference is non-null, applies the function to the object.
        /// </summary>
        /// <typeparam name="TSource">The input reference type.</typeparam>
        /// <typeparam name="TResult">The result type.</typeparam>
        /// <param name="source">The optional input.</param>
        /// <param name="func">The function that receives the non-null input.</param>
        /// <returns>The function result if the input is present, otherwise the default for <typeparamref name="TResult" />.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="func" /> is <see langword="null" />.
        /// </exception>
        public static TResult? With<TSource, TResult>(this TSource? source,
            Func<TSource, TResult?> func)
            where TSource : class?
        {
            return With(source, func, () => default);
        }

        /// <summary>
        /// If the reference is non-null, applies the function to the object.
        /// </summary>
        /// <typeparam name="TSource">The input reference type.</typeparam>
        /// <typeparam name="TResult">The result type.</typeparam>
        /// <param name="source">The optional input.</param>
        /// <param name="func">The function that receives the non-null input.</param>
        /// <param name="defaultValue">The result to use for a null input.</param>
        /// <returns>The function result if the input is present, otherwise <paramref name="defaultValue" />.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="func" /> is <see langword="null" />.
        /// </exception>
        public static TResult? With<TSource, TResult>(this TSource? source,
            Func<TSource, TResult?> func, TResult? defaultValue)
            where TSource : class?
        {
            return With(source, func, () => defaultValue);
        }

        /// <summary>
        /// If the reference is non-null, applies the function to the object.
        /// </summary>
        /// <typeparam name="TSource">The input reference type.</typeparam>
        /// <typeparam name="TResult">The result type.</typeparam>
        /// <param name="source">The optional input.</param>
        /// <param name="func">The function that receives the non-null input.</param>
        /// <param name="defaultValueFunc">The function to call only for a null input.</param>
        /// <returns>The function result if the input is present, otherwise the result of <paramref name="defaultValueFunc" />.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="func" /> or <paramref name="defaultValueFunc" /> is <see langword="null" />.
        /// </exception>
        public static TResult? With<TSource, TResult>(this TSource? source,
         Func<TSource, TResult?> func, Func<TResult?> defaultValueFunc)
            where TSource : class?
        {
            ArgumentNullException.ThrowIfNull(func);
            ArgumentNullException.ThrowIfNull(defaultValueFunc);

            return source is not null
                ? func(source)
                : defaultValueFunc();
        }

        /// <summary>
        /// If the input has a value, applies the function to that value.
        /// </summary>
        /// <typeparam name="TSource">The input value type.</typeparam>
        /// <typeparam name="TResult">The result type.</typeparam>
        /// <param name="source">The optional input.</param>
        /// <param name="func">The function that receives the non-null input.</param>
        /// <returns>The function result if the input is present, otherwise the default for <typeparamref name="TResult" />.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="func" /> is <see langword="null" />.
        /// </exception>
        public static TResult? With<TSource, TResult>(this TSource? source,
            Func<TSource, TResult?> func)
            where TSource : struct
        {
            return With(source, func, () => default);
        }

        /// <summary>
        /// If the input has a value, applies the function to that value.
        /// </summary>
        /// <typeparam name="TSource">The input value type.</typeparam>
        /// <typeparam name="TResult">The result type.</typeparam>
        /// <param name="source">The optional input.</param>
        /// <param name="func">The function that receives the non-null input.</param>
        /// <param name="defaultValue">The result to use for a null input.</param>
        /// <returns>The function result if the input is present, otherwise <paramref name="defaultValue" />.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="func" /> is <see langword="null" />.
        /// </exception>
        public static TResult? With<TSource, TResult>(this TSource? source,
            Func<TSource, TResult?> func, TResult? defaultValue)
            where TSource : struct
        {
            return With(source, func, () => defaultValue);
        }

        /// <summary>
        /// If the input has a value, applies the function to that value.
        /// </summary>
        /// <typeparam name="TSource">The input value type.</typeparam>
        /// <typeparam name="TResult">The result type.</typeparam>
        /// <param name="source">The optional input.</param>
        /// <param name="func">The function that receives the non-null input.</param>
        /// <param name="defaultValueFunc">The function to call only for a null input.</param>
        /// <returns>The function result if the input is present, otherwise the result of <paramref name="defaultValueFunc" />.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="func" /> or <paramref name="defaultValueFunc" /> is <see langword="null" />.
        /// </exception>
        public static TResult? With<TSource, TResult>(this TSource? source,
            Func<TSource, TResult?> func, Func<TResult?> defaultValueFunc)
            where TSource : struct
        {
            ArgumentNullException.ThrowIfNull(func);
            ArgumentNullException.ThrowIfNull(defaultValueFunc);

            return source.HasValue
                ? func(source.Value)
                : defaultValueFunc();
        }

        #endregion

        #region Do

        /// <summary>
        /// Runs an action only for a non-null reference.
        /// </summary>
        /// <typeparam name="TSource">The input reference type.</typeparam>
        /// <param name="source">The optional input.</param>
        /// <param name="action">The action that receives the non-null input.</param>
        /// <returns>The original input, including <see langword="null" />.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="action" /> is <see langword="null" />.
        /// </exception>
        [return: NotNullIfNotNull("source")]
        public static TSource? Do<TSource>(this TSource? source, Action<TSource> action)
            where TSource : class?
        {
            ArgumentNullException.ThrowIfNull(action);

            if (source is not null)
            {
                action(source);
            }

            return source;
        }

        /// <summary>
        /// Runs an action only if the input has a value.
        /// </summary>
        /// <typeparam name="TSource">The input value type.</typeparam>
        /// <param name="source">The optional input.</param>
        /// <param name="action">The action that receives the non-null input.</param>
        /// <returns>The original input, including <see langword="null" />.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="action" /> is <see langword="null" />.
        /// </exception>
        [return: NotNullIfNotNull("source")]
        public static TSource? Do<TSource>(this TSource? source, Action<TSource> action)
            where TSource : struct
        {
            ArgumentNullException.ThrowIfNull(action);

            if (source.HasValue)
            {
                action(source.Value);
            }

            return source;
        }

        #endregion

        #region ApplyIf

        /// <summary>
        /// Applies a transformation when the condition holds.
        /// </summary>
        /// <typeparam name="TSource">The input type.</typeparam>
        /// <typeparam name="TResult">The result type.</typeparam>
        /// <param name="source">The input to transform.</param>
        /// <param name="condition">Set to <see langword="true" /> to transform the input.</param>
        /// <param name="func">The transformation to apply.</param>
        /// <returns>The transformed value if the condition holds, otherwise <paramref name="source" />.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="func" /> is <see langword="null" />.
        /// </exception>
        public static TResult ApplyIf<TSource, TResult>(this TSource source, bool condition,
            Func<TSource, TResult> func)
            where TSource : TResult
        {
            return ApplyIf(source, condition, func, () => source);
        }

        /// <summary>
        /// Applies a transformation when the condition holds.
        /// </summary>
        /// <typeparam name="TSource">The input type.</typeparam>
        /// <typeparam name="TResult">The result type.</typeparam>
        /// <param name="source">The input to transform.</param>
        /// <param name="condition">Set to <see langword="true" /> to transform the input.</param>
        /// <param name="func">The transformation to apply.</param>
        /// <param name="defaultValue">The fallback for a false condition.</param>
        /// <returns>The transformed value if the condition holds, otherwise <paramref name="defaultValue" />.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="func" /> is <see langword="null" />.
        /// </exception>
        public static TResult ApplyIf<TSource, TResult>(this TSource source, bool condition,
            Func<TSource, TResult> func, TResult defaultValue)
        {
            ArgumentNullException.ThrowIfNull(func);

            return ApplyIf(source, condition, func, () => defaultValue);
        }

        /// <summary>
        /// Applies a transformation when the condition holds.
        /// </summary>
        /// <typeparam name="TSource">The input type.</typeparam>
        /// <typeparam name="TResult">The result type.</typeparam>
        /// <param name="source">The input to transform.</param>
        /// <param name="condition">Set to <see langword="true" /> to transform the input.</param>
        /// <param name="func">The transformation to apply.</param>
        /// <param name="defaultValueFunc">The function to call only if the condition fails.</param>
        /// <returns>The transformed value if the condition holds, otherwise the result of <paramref name="defaultValueFunc" />.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="func" /> or <paramref name="defaultValueFunc" /> is <see langword="null" />.
        /// </exception>
        public static TResult ApplyIf<TSource, TResult>(this TSource source, bool condition,
           Func<TSource, TResult> func, Func<TResult> defaultValueFunc)
        {
            ArgumentNullException.ThrowIfNull(func);
            ArgumentNullException.ThrowIfNull(defaultValueFunc);

            return condition
                ? func(source)
                : defaultValueFunc();
        }

        /// <summary>
        /// Transforms the input only when it satisfies the predicate.
        /// </summary>
        /// <typeparam name="TSource">The input type.</typeparam>
        /// <param name="source">The input to transform.</param>
        /// <param name="condition">The predicate to evaluate on the input.</param>
        /// <param name="func">The transformation to apply.</param>
        /// <returns>The transformed value if the condition holds, otherwise <paramref name="source" />.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="condition" /> or <paramref name="func" /> is <see langword="null" />.
        /// </exception>
        public static TSource ApplyIf<TSource>(this TSource source, Func<TSource, bool> condition,
            Func<TSource, TSource> func)
        {
            return ApplyIf(source, condition, func, () => source);
        }

        /// <summary>
        /// Transforms the input only when it satisfies the predicate.
        /// </summary>
        /// <typeparam name="TSource">The input type.</typeparam>
        /// <typeparam name="TResult">The result type.</typeparam>
        /// <param name="source">The input to transform.</param>
        /// <param name="condition">The predicate to evaluate on the input.</param>
        /// <param name="func">The transformation to apply.</param>
        /// <param name="defaultValue">The fallback for a false condition.</param>
        /// <returns>The transformed value if the condition holds, otherwise <paramref name="defaultValue" />.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="condition" /> or <paramref name="func" /> is <see langword="null" />.
        /// </exception>
        public static TResult ApplyIf<TSource, TResult>(this TSource source,
            Func<TSource, bool> condition, Func<TSource, TResult> func, TResult defaultValue)
        {
            return ApplyIf(source, condition, func, () => defaultValue);
        }

        /// <summary>
        /// Transforms the input only when it satisfies the predicate.
        /// </summary>
        /// <typeparam name="TSource">The input type.</typeparam>
        /// <typeparam name="TResult">The result type.</typeparam>
        /// <param name="source">The input to transform.</param>
        /// <param name="condition">The predicate to evaluate on the input.</param>
        /// <param name="func">The transformation to apply.</param>
        /// <param name="defaultValueFunc">The function to call only if the condition fails.</param>
        /// <returns>The transformed value if the condition holds, otherwise the result of <paramref name="defaultValueFunc" />.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="condition" /> or <paramref name="func" /> or <paramref name="defaultValueFunc" /> is <see langword="null" />.
        /// </exception>
        public static TResult ApplyIf<TSource, TResult>(this TSource source,
            Func<TSource, bool> condition, Func<TSource, TResult> func,
            Func<TResult> defaultValueFunc)
        {
            ArgumentNullException.ThrowIfNull(condition);

            return ApplyIf(source, condition(source), func, defaultValueFunc);
        }

        #endregion

        #region To

        /// <summary>
        /// Passes the input to the supplied function.
        /// </summary>
        /// <typeparam name="TSource">The input type.</typeparam>
        /// <typeparam name="TResult">The result type.</typeparam>
        /// <param name="source">The input to pass through.</param>
        /// <param name="func">The conversion function.</param>
        /// <returns>The result of the function.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="func" /> is <see langword="null" />.
        /// </exception>
        public static TResult To<TSource, TResult>(this TSource source, Func<TSource, TResult> func)
        {
            ArgumentNullException.ThrowIfNull(func);

            return func(source);
        }

        /// <summary>
        /// Casts the object directly to the requested type.
        /// </summary>
        /// <typeparam name="TResult">The target type.</typeparam>
        /// <param name="value">The object to cast.</param>
        /// <returns>The cast value, or <see langword="null" /> for null input if the result type allows it.</returns>
        /// <exception cref="InvalidCastException">
        /// The runtime type does not support the cast.
        /// </exception>
        /// <exception cref="NullReferenceException">
        /// A non-nullable value type cannot hold the null input.
        /// </exception>
        public static TResult? To<TResult>(this object? value)
        {
            try
            {
                return (TResult?) value;
            }
            catch (InvalidCastException ex)
            {
                string message = FormatErrorMessage<TResult>(value);

                throw new InvalidCastException(message, ex);
            }
        }

        #endregion

        #region Helpers Methods

        private static string FormatErrorMessage<T>(object? value)
        {
            return value is null
                ? InvalidNullCast<T>()
                : InvalidCast<T>(value);
        }

        private static string InvalidCast<T>(object value)
        {
            return $"Cannot cast object '{value}' of type '{value.GetType()}' to the " +
                   $"object of type '{typeof(T).Name}'.";
        }

        private static string InvalidNullCast<T>()
        {
            return $"The desired type '{typeof(T).Name}' does not support null objects.";
        }

        #endregion
    }
}
