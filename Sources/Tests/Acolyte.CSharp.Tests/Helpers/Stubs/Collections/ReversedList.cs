using System.Collections.Generic;

namespace Acolyte.Tests.Helpers.Stubs.Collections;

internal sealed class ReversedList : List<int>, IEnumerable<int>
{
    public int Enumerations { get; private set; }

    public ReversedList()
    {
    }

    public ReversedList(IEnumerable<int> items)
        : base(items)
    {
    }

    IEnumerator<int> IEnumerable<int>.GetEnumerator()
    {
        ++Enumerations;
        for (int i = Count - 1; i >= 0; --i) yield return this[i];
    }
}
