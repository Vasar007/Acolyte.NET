using System;
using System.Linq.Expressions;
using Acolyte.Assertions;

namespace Acolyte.Linq.Expressions;

/// <summary>
/// Class to cast to type <typeparamref name="TTarget"/>.
/// </summary>
/// <typeparam name="TTarget">The target type.</typeparam>
public static class CastTo<TTarget>
{
    // Optimized code reads a static read-only field as a constant.
    // Without a conversion, the field is null, and each call compiles again to throw the documented exception.
    private static class UncheckedCache<TSource>
    {
        public static readonly Func<TSource, TTarget>? Caster = CompileOrNull<TSource>(Expression.Convert);
    }

    private static class CheckedCache<TSource>
    {
        public static readonly Func<TSource, TTarget>? Caster = CompileOrNull<TSource>(Expression.ConvertChecked);
    }

    private static Func<TSource, TTarget>? CompileOrNull<TSource>(
        Func<Expression, Type, UnaryExpression> conversionBodyFactory)
    {
        try
        {
            return Compile<TSource>(conversionBodyFactory);
        }
        catch (InvalidOperationException)
        {
            return null;
        }
    }

    private static Func<TSource, TTarget> Compile<TSource>(
        Func<Expression, Type, UnaryExpression> conversionBodyFactory)
    {
        var parameter = Expression.Parameter(typeof(TSource));
        var conversionBody = conversionBodyFactory(parameter, typeof(TTarget));

        return Expression
            .Lambda<Func<TSource, TTarget>>(conversionBody, parameter)
            .Compile();
    }

    /// <summary>
    /// Casts <typeparamref name="TSource"/> to <typeparamref name="TTarget"/> applying
    /// conversion operation without overflow check. This does not cause boxing for value types.
    /// Useful in generic methods.
    /// </summary>
    /// <typeparam name="TSource">
    /// The source type to cast from. Usually a generic type.
    /// </typeparam>
    /// <returns>Casted value.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// No conversion operator is defined between <typeparamref name="TSource" /> and
    /// <typeparamref name="TTarget" />.
    /// </exception>
    public static TTarget From<TSource>(TSource source)
    {
        source.ThrowIfNullValue(assertOnPureValueTypes: false);

        var caster = UncheckedCache<TSource>.Caster ?? Compile<TSource>(Expression.Convert);

        return caster(source);
    }

    /// <summary>
    /// Casts <typeparamref name="TSource"/> to <typeparamref name="TTarget"/> applying
    /// conversion operation that throws an exception if the target type is overflowed.
    /// This does not cause boxing for value types.
    /// Useful in generic methods.
    /// </summary>
    /// <typeparam name="TSource">
    /// The source type to cast from. Usually a generic type.
    /// </typeparam>
    /// <returns>Casted value.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// No conversion operator is defined between <typeparamref name="TSource" /> and
    /// <typeparamref name="TTarget" />.
    /// </exception>
    /// <exception cref="OverflowException">
    /// Conversion operation resulted in an overflow.
    /// </exception>
    public static TTarget FromChecked<TSource>(TSource source)
    {
        source.ThrowIfNullValue(assertOnPureValueTypes: false);

        var caster = CheckedCache<TSource>.Caster ?? Compile<TSource>(Expression.ConvertChecked);

        return caster(source);
    }
}
