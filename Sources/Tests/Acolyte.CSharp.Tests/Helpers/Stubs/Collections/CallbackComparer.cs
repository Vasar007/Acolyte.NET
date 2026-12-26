using System;
using System.Collections.Generic;

namespace Acolyte.Tests.Helpers.Stubs.Collections;

/// <summary>
/// Runs a callback once inside the next call of a dictionary.
/// </summary>
internal sealed class CallbackComparer : IEqualityComparer<string>
{
    public Action? OnNextEquals { get; set; }

    public Action? OnNextHash { get; set; }

    public CallbackComparer()
    {
    }

    public bool Equals(string? x, string? y)
    {
        Action? callback = OnNextEquals;
        OnNextEquals = null;
        callback?.Invoke();
        return x == y;
    }

    public int GetHashCode(string obj)
    {
        Action? callback = OnNextHash;
        OnNextHash = null;
        callback?.Invoke();
        return obj.Length;
    }
}
