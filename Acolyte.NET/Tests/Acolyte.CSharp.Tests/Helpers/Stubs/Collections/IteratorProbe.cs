using System;
using System.Collections;
using System.Collections.Generic;

namespace Acolyte.Tests.Helpers.Stubs.Collections
{
    internal sealed class IteratorProbe : IEnumerable<string?>
    {
        private readonly string?[] _prefix;

        public int EnumeratorCount { get; private set; }
        public bool WasDisposed { get; private set; }

        public IteratorProbe(params string?[] prefix)
        {
            _prefix = prefix;
        }

        public IEnumerator<string?> GetEnumerator()
        {
            ++EnumeratorCount;
            return ReadPrefix();
        }

        private IEnumerator<string?> ReadPrefix()
        {
            try
            {
                foreach (var item in _prefix) yield return item;
                throw new InvalidOperationException("The scan continued past the expected prefix.");
            }
            finally
            {
                WasDisposed = true;
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
