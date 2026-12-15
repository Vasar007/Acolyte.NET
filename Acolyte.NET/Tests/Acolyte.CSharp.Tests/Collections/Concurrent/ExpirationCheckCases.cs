using System.Collections;
using System.Collections.Generic;

namespace Acolyte.Tests.Collections.Concurrent
{
    public enum ExpirationCheck
    {
        CleanupScan,
        BeforeRemoval,
    }

    internal sealed class ExpirationCheckCases : IEnumerable<object[]>
    {
        public ExpirationCheckCases()
        {
        }

        public IEnumerator<object[]> GetEnumerator()
        {
            yield return [ExpirationCheck.CleanupScan];
            yield return [ExpirationCheck.BeforeRemoval];
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
