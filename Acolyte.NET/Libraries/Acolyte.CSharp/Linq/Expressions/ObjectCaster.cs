using System;
using System.Collections.Concurrent;
using System.Linq.Expressions;
using Acolyte.Reflection;

namespace Acolyte.Linq.Expressions
{
    /// <summary>
    /// Class to cast boxed type to other boxed type.
    /// </summary>
    public static class ObjectCaster
    {
        private static readonly ConcurrentDictionary<
            (Type From, Type To, bool IsChecked), Func<object, object>> Cache = new();

        /// <summary>
        /// Converts an object from its runtime type with unchecked arithmetic.
        /// </summary>
        /// <param name="toType">The destination type.</param>
        /// <param name="value">The object to convert.</param>
        /// <returns>The result of the compiled conversion.</returns>
        /// <exception cref="ArgumentNullException">The destination type or input value is null.</exception>
        /// <exception cref="InvalidOperationException">The expression has no conversion between these types.</exception>
        public static object Cast(Type toType, object value)
        {
            ArgumentNullException.ThrowIfNull(toType);
            ArgumentNullException.ThrowIfNull(value);

            var converter = Cache.GetOrAdd((value.GetType(), toType, IsChecked: false), CreateConverter);
            return converter(value);
        }

        /// <summary>
        /// Converts an object from its runtime type with checked arithmetic.
        /// </summary>
        /// <param name="toType">The destination type.</param>
        /// <param name="value">The object to convert.</param>
        /// <returns>The result of the compiled conversion.</returns>
        /// <exception cref="ArgumentNullException">The destination type or input value is null.</exception>
        /// <exception cref="InvalidOperationException">The expression has no conversion between these types.</exception>
        /// <exception cref="OverflowException">The checked conversion overflows.</exception>
        public static object CastChecked(Type toType, object value)
        {
            ArgumentNullException.ThrowIfNull(toType);
            ArgumentNullException.ThrowIfNull(value);

            var converter = Cache.GetOrAdd((value.GetType(), toType, IsChecked: true), CreateConverter);
            return converter(value);
        }

        private static Func<object, object> CreateConverter((Type From, Type To, bool IsChecked) key)
        {
            Func<Expression, Type, UnaryExpression> convert = key.IsChecked
                ? Expression.ConvertChecked
                : Expression.Convert;
            var parameter = Expression.Parameter(TypesForReflection.Object);
            var expression = convert(parameter, key.From);
            expression = convert(expression, key.To);
            expression = convert(expression, TypesForReflection.Object);

            return Expression
                .Lambda<Func<object, object>>(expression, parameter)
                .Compile();
        }
    }
}
