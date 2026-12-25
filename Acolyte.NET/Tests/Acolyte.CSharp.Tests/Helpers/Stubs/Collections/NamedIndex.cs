using System;
using System.Collections.Generic;

namespace Acolyte.Tests.Helpers.Stubs.Collections;

internal sealed class NamedIndex : Dictionary<string, int>, IDictionary<string, int>
{
    public const string Message = "The name is empty.";

    void IDictionary<string, int>.Add(string key, int value)
    {
        if (key.Length == 0)
        {
            throw new ArgumentException(Message, nameof(key));
        }

        Add(key, value);
    }
}
