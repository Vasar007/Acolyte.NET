using System;
using System.Collections.Generic;

namespace Acolyte.Tests.Helpers.Stubs.Collections;

internal sealed class SwitchComparer : IEqualityComparer<string>
{
    public bool IsBroken { get; set; }

    public Action? OnHash { get; set; }

    public bool Equals(string? x, string? y)
    {
        return string.Equals(x, y, StringComparison.OrdinalIgnoreCase);
    }

    public int GetHashCode(string obj)
    {
        OnHash?.Invoke();
        return IsBroken ? throw new FormatException() : obj.Length;
    }
}
