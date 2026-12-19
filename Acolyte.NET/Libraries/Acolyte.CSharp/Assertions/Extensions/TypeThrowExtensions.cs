using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Acolyte.Assertions;

public static partial class ThrowsExtensions
{
    /// <summary>
    /// Rejects a type that can be assigned to <paramref name="targetType" />.
    /// </summary>
    /// <param name="type">
    /// The source type.
    /// </param>
    /// <param name="targetType">
    /// The type to exclude, along with its derived types and implementations.
    /// </param>
    /// <param name="paramName">
    /// The name to report for the source type. By default, C# supplies the caller expression.
    /// </param>
    /// <returns>
    /// The original source type.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Either type is <see langword="null" />.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <see cref="Type.IsAssignableTo" /> returns <see langword="true" /> for the target type.
    /// </exception>
    public static Type ThrowIfIsAssignableTo(
        [NotNull] this Type? type,
        [NotNull] Type? targetType,
        [CallerArgumentExpression(nameof(type))] string? paramName = null)
    {
        return ValidateAssignment(type, targetType, paramName, null, fromTarget: false, required: false);
    }

    /// <summary>
    /// Uses the supplied message if a value of this type can be assigned to the target type.
    /// </summary>
    public static Type ThrowIfIsAssignableToWithCustomError(
        [NotNull] this Type? type,
        [NotNull] Type? targetType,
        string errorMessage,
        [CallerArgumentExpression(nameof(type))] string? paramName = null)
    {
        errorMessage.ThrowIfNull();
        return ValidateAssignment(type, targetType, paramName, errorMessage, fromTarget: false, required: false);
    }

    /// <summary>
    /// Rejects a type whose values cannot be assigned to <paramref name="targetType" />.
    /// </summary>
    public static Type ThrowIfIsNotAssignableTo(
        [NotNull] this Type? type,
        [NotNull] Type? targetType,
        [CallerArgumentExpression(nameof(type))] string? paramName = null)
    {
        return ValidateAssignment(type, targetType, paramName, null, fromTarget: false, required: true);
    }

    /// <summary>
    /// Uses the supplied message if a value of this type cannot be assigned to the target type.
    /// </summary>
    public static Type ThrowIfIsNotAssignableToWithCustomError(
        [NotNull] this Type? type,
        [NotNull] Type? targetType,
        string errorMessage,
        [CallerArgumentExpression(nameof(type))] string? paramName = null)
    {
        errorMessage.ThrowIfNull();
        return ValidateAssignment(type, targetType, paramName, errorMessage, fromTarget: false, required: true);
    }

    /// <summary>
    /// Rejects a type that accepts values of <paramref name="targetType" />.
    /// </summary>
    public static Type ThrowIfIsAssignableFrom(
        [NotNull] this Type? type,
        [NotNull] Type? targetType,
        [CallerArgumentExpression(nameof(type))] string? paramName = null)
    {
        return ValidateAssignment(type, targetType, paramName, null, fromTarget: true, required: false);
    }

    /// <summary>
    /// Uses the supplied message if this type accepts values of the target type.
    /// </summary>
    public static Type ThrowIfIsAssignableFromWithCustomError(
        [NotNull] this Type? type,
        [NotNull] Type? targetType,
        string errorMessage,
        [CallerArgumentExpression(nameof(type))] string? paramName = null)
    {
        errorMessage.ThrowIfNull();
        return ValidateAssignment(type, targetType, paramName, errorMessage, fromTarget: true, required: false);
    }

    /// <summary>
    /// Rejects a type that cannot accept values of <paramref name="targetType" />.
    /// </summary>
    public static Type ThrowIfIsNotAssignableFrom(
        [NotNull] this Type? type,
        [NotNull] Type? targetType,
        [CallerArgumentExpression(nameof(type))] string? paramName = null)
    {
        return ValidateAssignment(type, targetType, paramName, null, fromTarget: true, required: true);
    }

    /// <summary>
    /// Uses the supplied message if this type cannot accept values of the target type.
    /// </summary>
    public static Type ThrowIfIsNotAssignableFromWithCustomError(
        [NotNull] this Type? type,
        [NotNull] Type? targetType,
        string errorMessage,
        [CallerArgumentExpression(nameof(type))] string? paramName = null)
    {
        errorMessage.ThrowIfNull();
        return ValidateAssignment(type, targetType, paramName, errorMessage, fromTarget: true, required: true);
    }

    /// <summary>
    /// Rejects <see cref="IDisposable" /> and types that implement it.
    /// </summary>
    /// <param name="type">
    /// The source type.
    /// </param>
    /// <param name="paramName">
    /// The name to report for the source type. By default, C# supplies the caller expression.
    /// </param>
    /// <returns>
    /// The original source type.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="type" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// The source type is assignable to <see cref="IDisposable" />.
    /// </exception>
    public static Type ThrowIfDisposable(
        [NotNull] this Type? type,
        [CallerArgumentExpression(nameof(type))] string? paramName = null)
    {
        return type.ThrowIfIsAssignableTo(typeof(IDisposable), paramName);
    }

    /// <summary>
    /// Uses the supplied message for types that support synchronous disposal.
    /// </summary>
    public static Type ThrowIfDisposableWithCustomError(
        [NotNull] this Type? type,
        string errorMessage,
        [CallerArgumentExpression(nameof(type))] string? paramName = null)
    {
        return type.ThrowIfIsAssignableToWithCustomError(typeof(IDisposable), errorMessage, paramName);
    }

    /// <summary>
    /// Rejects <see cref="IAsyncDisposable" /> and types that implement it.
    /// </summary>
    public static Type ThrowIfAsyncDisposable(
        [NotNull] this Type? type,
        [CallerArgumentExpression(nameof(type))] string? paramName = null)
    {
        return type.ThrowIfIsAssignableTo(typeof(IAsyncDisposable), paramName);
    }

    /// <summary>
    /// Uses the supplied message for types that support asynchronous disposal.
    /// </summary>
    public static Type ThrowIfAsyncDisposableWithCustomError(
        [NotNull] this Type? type,
        string errorMessage,
        [CallerArgumentExpression(nameof(type))] string? paramName = null)
    {
        return type.ThrowIfIsAssignableToWithCustomError(typeof(IAsyncDisposable), errorMessage, paramName);
    }

    /// <summary>
    /// Rejects types that support synchronous or asynchronous disposal.
    /// </summary>
    public static Type ThrowIfAnyDisposable(
        [NotNull] this Type? type,
        [CallerArgumentExpression(nameof(type))] string? paramName = null)
    {
        type.ThrowIfDisposable(paramName);
        return type.ThrowIfAsyncDisposable(paramName);
    }

    /// <summary>
    /// Uses the supplied message for types that support either form of disposal.
    /// </summary>
    public static Type ThrowIfAnyDisposableWithCustomError(
        [NotNull] this Type? type,
        string errorMessage,
        [CallerArgumentExpression(nameof(type))] string? paramName = null)
    {
        type.ThrowIfDisposableWithCustomError(errorMessage, paramName);
        return type.ThrowIfAsyncDisposableWithCustomError(errorMessage, paramName);
    }

    private static Type ValidateAssignment(
        [NotNull] Type? type,
        [NotNull] Type? targetType,
        string? paramName,
        string? errorMessage,
        bool fromTarget,
        bool required)
    {
        ArgumentNullException.ThrowIfNull(type, paramName);
        ArgumentNullException.ThrowIfNull(targetType);

        Type source = fromTarget ? targetType : type;
        Type destination = fromTarget ? type : targetType;
        if (source.IsAssignableTo(destination) != required)
        {
            string requirement = required ? "must" : "must not";
            throw new ArgumentException(
                errorMessage ?? $"Type '{source}' {requirement} be assignable to '{destination}'.",
                paramName
            );
        }

        return type;
    }
}
