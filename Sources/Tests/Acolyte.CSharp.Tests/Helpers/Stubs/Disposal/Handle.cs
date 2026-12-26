using System;
using System.Collections.Generic;

namespace Acolyte.Tests.Helpers.Stubs.Disposal;

internal readonly struct Handle : IDisposable
{
    private readonly int _id;
    private readonly List<int>? _calls;

    public static int Undefined { get; set; }

    public Handle(int id, List<int>? calls)
    {
        _id = id;
        _calls = calls;
    }

    public void Dispose()
    {
        if (_calls is null) ++Undefined;
        _calls?.Add(_id);
    }
}
