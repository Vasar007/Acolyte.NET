using System;
using System.Collections;
using System.Collections.Generic;

namespace Acolyte.Tests.Linq.ForEachAsync;

/// <summary>
/// A sequence that cannot start.
/// </summary>
internal sealed class BrokenSource : IEnumerable<int>
{
    public IEnumerator<int> GetEnumerator() => throw new NotSupportedException();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
