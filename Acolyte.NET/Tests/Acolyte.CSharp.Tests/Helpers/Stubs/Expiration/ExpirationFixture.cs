using System;
using Acolyte.Collections.Concurrent;

namespace Acolyte.Tests.Helpers.Stubs.Expiration
{
    internal sealed class ExpirationFixture
    {
        public DateTime Now { get; }
        public DateTime ExpiredEntryCreated { get; }
        public TimeBasedConcurrentDictionary<int, Entry> Dictionary { get; }

        public ExpirationFixture(TimeSpan lifeTime, TimeSpan expiredEntryAge)
        {
            Now = DateTime.UtcNow;
            ExpiredEntryCreated = Now - expiredEntryAge;
            Dictionary = new TimeBasedConcurrentDictionary<int, Entry>(lifeTime);
        }
    }
}
