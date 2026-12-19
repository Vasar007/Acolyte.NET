using System;
using System.Runtime.CompilerServices;

namespace Acolyte.Assertions;

public static partial class ThrowsExtensions
{
    /// <summary>
    /// Returns the identifier or throws if it is empty.
    /// </summary>
    public static Guid ThrowIfEmpty(this Guid guid, [CallerArgumentExpression(nameof(guid))] string? paramName = null)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(guid, Guid.Empty, paramName);
        return guid;
    }
}
