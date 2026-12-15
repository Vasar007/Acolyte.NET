using System;
using System.Collections;

namespace Acolyte.Tests.Helpers.Stubs.Collections
{
    internal sealed class CountOnlyCollection : ArrayList
    {
        public CountOnlyCollection()
        {
        }

        public override IEnumerator GetEnumerator()
        {
            throw new InvalidOperationException("Use the collection count.");
        }
    }
}
