using System;
using System.Collections.Generic;

namespace Acolyte.Tests.Helpers.Stubs.Collections;

internal sealed class FailingComparer : IEqualityComparer<string>
{
    public const string BadValue = "bad";

    public bool Equals(string? x, string? y)
    {
        return x == y;
    }

    public int GetHashCode(string obj)
    {
        return obj == BadValue ? throw new FormatException() : obj.Length;
    }
}
