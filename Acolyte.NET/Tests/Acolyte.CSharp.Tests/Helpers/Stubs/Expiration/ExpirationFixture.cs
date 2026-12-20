using System;
using Acolyte.Collections.Concurrent;

namespace Acolyte.Tests.Helpers.Stubs.Expiration
{
    internal sealed class ExpirationFixture
    {
        private readonly TestClock _clock = new();

        public DateTime Now => _clock.GetUtcNow().UtcDateTime;
        public DateTime ExpiredEntryCreated { get; }
        public TimeBasedConcurrentDictionary<int, Entry> Dictionary { get; }

        public ExpirationFixture(TimeSpan lifeTime, TimeSpan expiredEntryAge)
        {
            ExpiredEntryCreated = Now - expiredEntryAge;
            Dictionary = new TimeBasedConcurrentDictionary<int, Entry>(lifeTime) { TimeProvider = _clock };
        }

        public void Advance(TimeSpan elapsed) => _clock.Now += elapsed;

        private sealed class TestClock : TimeProvider
        {
            public DateTimeOffset Now { get; set; } = DateTimeOffset.UnixEpoch;

            public override DateTimeOffset GetUtcNow() => Now;
        }
    }
}
