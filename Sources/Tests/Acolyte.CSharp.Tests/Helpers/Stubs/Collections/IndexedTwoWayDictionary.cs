using System.Collections.Generic;
using Acolyte.Collections;

namespace Acolyte.Tests.Helpers.Stubs.Collections;

internal sealed class IndexedTwoWayDictionary : TwoWayDictionary<string, int>
{
    public IndexedTwoWayDictionary(IDictionary<string, int> forward, IDictionary<int, string> reverse)
        : base(forward, reverse)
    {
    }
}
