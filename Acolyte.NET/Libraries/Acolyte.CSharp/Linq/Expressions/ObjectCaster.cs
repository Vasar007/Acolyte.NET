using System;
using System.Collections.Concurrent;
using System.Linq.Expressions;
using Acolyte.Assertions;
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

        public static object Cast(Type toType, object value)
        {
            toType.ThrowIfNull(nameof(toType));
            value.ThrowIfNull(nameof(value));

            var converter = Cache.GetOrAdd((value.GetType(), toType, IsChecked: false), CreateConverter);
            return converter(value);
        }

        public static object CastChecked(Type toType, object value)
        {
            toType.ThrowIfNull(nameof(toType));
            value.ThrowIfNull(nameof(value));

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
