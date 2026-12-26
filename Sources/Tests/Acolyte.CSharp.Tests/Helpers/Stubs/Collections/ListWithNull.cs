using System.Collections;
using System.Collections.Generic;

namespace Acolyte.Tests.Helpers.Stubs.Collections;

internal sealed class ListWithNull : List<int>, IEnumerable
{
    IEnumerator IEnumerable.GetEnumerator()
    {
        yield return null;
    }
}
