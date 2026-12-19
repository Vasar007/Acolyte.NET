using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Acolyte.Assertions;

public static partial class ThrowsExtensions
{
    /// <summary>
    /// Returns the original URI if it is absolute.
    /// </summary>
    /// <exception cref="ArgumentNullException">
    /// The URI is null.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// The URI is relative.
    /// </exception>
    public static Uri ThrowIfNotAbsolute(
        [NotNull] this Uri? uri,
        [CallerArgumentExpression(nameof(uri))] string? paramName = null)
    {
        ArgumentNullException.ThrowIfNull(uri, paramName);
        if (!uri.IsAbsoluteUri)
        {
            throw new ArgumentException("The URI must be absolute.", paramName);
        }

        return uri;
    }

    /// <summary>
    /// Returns the original URI if it is relative.
    /// </summary>
    /// <exception cref="ArgumentNullException">
    /// The URI is null.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// The URI is absolute.
    /// </exception>
    public static Uri ThrowIfNotRelative(
        [NotNull] this Uri? uri,
        [CallerArgumentExpression(nameof(uri))] string? paramName = null)
    {
        ArgumentNullException.ThrowIfNull(uri, paramName);
        if (uri.IsAbsoluteUri)
        {
            throw new ArgumentException("The URI must be relative.", paramName);
        }

        return uri;
    }
}
