using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Acolyte.Assertions;

public static partial class ThrowsExtensions
{
    /// <summary>
    /// Returns the string or throws if it is null or empty.
    /// </summary>
    public static string ThrowIfNullOrEmpty(
        [NotNull] this string? str,
        [CallerArgumentExpression(nameof(str))] string? paramName = null)
    {
        ArgumentException.ThrowIfNullOrEmpty(str, paramName);
        return str;
    }

    /// <summary>
    /// Returns the string or throws if it is null, empty or contains only whitespace.
    /// </summary>
    public static string ThrowIfNullOrWhiteSpace(
        [NotNull] this string? str,
        [CallerArgumentExpression(nameof(str))] string? paramName = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(str, paramName);
        return str;
    }
}
