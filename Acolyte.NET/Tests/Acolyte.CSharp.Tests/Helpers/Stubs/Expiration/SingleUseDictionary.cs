using System;
using System.Collections.Generic;

namespace Acolyte.Tests.Helpers.Stubs.Expiration;

internal sealed class SingleUseDictionary(KeyValuePair<int, Entry> entry) :
    Dictionary<int, Entry>, IEnumerable<KeyValuePair<int, Entry>>
{
    private bool _used;

IEnumerator<KeyValuePair<int, Entry>> IEnumerable<KeyValuePair<int, Entry>>.GetEnumerator()
{
    if (_used) throw new InvalidOperationException("The source was enumerated twice.");
    _used = true;
    yield return entry;
}
}
