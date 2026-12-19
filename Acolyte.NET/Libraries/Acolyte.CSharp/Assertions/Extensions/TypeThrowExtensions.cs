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
        ArgumentNullException.ThrowIfNull(type, paramName);
        ArgumentNullException.ThrowIfNull(targetType);

        if (type.IsAssignableTo(targetType))
        {
            throw new ArgumentException($"Type '{type}' must not be assignable to '{targetType}'.", paramName);
        }

        return type;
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
}
