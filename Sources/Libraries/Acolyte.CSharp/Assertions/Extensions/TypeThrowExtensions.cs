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
    /// The type to compare with the source type.
    /// </param>
    /// <param name="errorMessage">
    /// The message for a failed type check. Omit it or pass null to use the default message.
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
        string? errorMessage = null,
        [CallerArgumentExpression(nameof(type))] string? paramName = null)
    {
        return ValidateAssignment(type, targetType, errorMessage, paramName, fromTarget: false, required: false);
    }

    /// <summary>
    /// Rejects a type whose values cannot be assigned to <paramref name="targetType" />.
    /// </summary>
    /// <inheritdoc cref="ThrowIfIsAssignableTo" path="//param|//returns" />
    public static Type ThrowIfIsNotAssignableTo(
        [NotNull] this Type? type,
        [NotNull] Type? targetType,
        string? errorMessage = null,
        [CallerArgumentExpression(nameof(type))] string? paramName = null)
    {
        return ValidateAssignment(type, targetType, errorMessage, paramName, fromTarget: false, required: true);
    }

    /// <summary>
    /// Rejects a type that accepts values of <paramref name="targetType" />.
    /// </summary>
    /// <inheritdoc cref="ThrowIfIsAssignableTo" path="//param|//returns" />
    public static Type ThrowIfIsAssignableFrom(
        [NotNull] this Type? type,
        [NotNull] Type? targetType,
        string? errorMessage = null,
        [CallerArgumentExpression(nameof(type))] string? paramName = null)
    {
        return ValidateAssignment(type, targetType, errorMessage, paramName, fromTarget: true, required: false);
    }

    /// <summary>
    /// Rejects a type that cannot accept values of <paramref name="targetType" />.
    /// </summary>
    /// <inheritdoc cref="ThrowIfIsAssignableTo" path="//param|//returns" />
    public static Type ThrowIfIsNotAssignableFrom(
        [NotNull] this Type? type,
        [NotNull] Type? targetType,
        string? errorMessage = null,
        [CallerArgumentExpression(nameof(type))] string? paramName = null)
    {
        return ValidateAssignment(type, targetType, errorMessage, paramName, fromTarget: true, required: true);
    }

    /// <summary>
    /// Rejects <see cref="IDisposable" /> and types that implement it.
    /// </summary>
    /// <param name="type">
    /// The source type.
    /// </param>
    /// <param name="errorMessage">
    /// The message for a failed type check. Omit it or pass null to use the default message.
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
        string? errorMessage = null,
        [CallerArgumentExpression(nameof(type))] string? paramName = null)
    {
        return type.ThrowIfIsAssignableTo(typeof(IDisposable), errorMessage, paramName);
    }

    /// <summary>
    /// Rejects <see cref="IAsyncDisposable" /> and types that implement it.
    /// </summary>
    /// <inheritdoc cref="ThrowIfDisposable" path="//param|//returns" />
    public static Type ThrowIfAsyncDisposable(
        [NotNull] this Type? type,
        string? errorMessage = null,
        [CallerArgumentExpression(nameof(type))] string? paramName = null)
    {
        return type.ThrowIfIsAssignableTo(typeof(IAsyncDisposable), errorMessage, paramName);
    }

    /// <summary>
    /// Rejects types that support synchronous or asynchronous disposal.
    /// </summary>
    /// <inheritdoc cref="ThrowIfDisposable" path="//param|//returns" />
    public static Type ThrowIfAnyDisposable(
        [NotNull] this Type? type,
        string? errorMessage = null,
        [CallerArgumentExpression(nameof(type))] string? paramName = null)
    {
        type.ThrowIfDisposable(errorMessage, paramName);
        return type.ThrowIfAsyncDisposable(errorMessage, paramName);
    }

    private static Type ValidateAssignment(
        [NotNull] Type? type,
        [NotNull] Type? targetType,
        string? errorMessage,
        string? paramName,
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
