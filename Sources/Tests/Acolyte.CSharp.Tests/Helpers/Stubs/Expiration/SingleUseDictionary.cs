using System;
using System.Collections.Generic;

namespace Acolyte.Tests.Helpers.Stubs.Expiration;

internal sealed class SingleUseDictionary :
    Dictionary<int, Entry>, IEnumerable<KeyValuePair<int, Entry>>
{
    private readonly KeyValuePair<int, Entry> _entry;
    private bool _used;

    public SingleUseDictionary(KeyValuePair<int, Entry> entry)
    {
        _entry = entry;
    }

    IEnumerator<KeyValuePair<int, Entry>> IEnumerable<KeyValuePair<int, Entry>>.GetEnumerator()
    {
        if (_used) throw new InvalidOperationException("The source was enumerated twice.");
        _used = true;
        yield return _entry;
    }
}
