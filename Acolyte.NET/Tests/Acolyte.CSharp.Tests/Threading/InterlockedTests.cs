using System.Threading;
using System.Threading.Tasks;
using Acolyte.Threading;
using Xunit;

namespace Acolyte.Tests.Threading
{
    public sealed class InterlockedTests
    {
        public InterlockedTests()
        {
        }

        [Theory]
        [InlineData(false, false)]
        [InlineData(false, true)]
        [InlineData(true, false)]
        [InlineData(true, true)]
        public void ExchangeReturnsPreviousAndTrySetReportsChange(bool initial, bool desired)
        {
            bool flag = initial;
            bool reference = initial;

            bool previous = Interlocked.Exchange(ref reference, desired);
            bool changed = InterlockedBoolean.TrySet(ref flag, desired);

            Assert.Equal(initial, previous);
            Assert.Equal(initial != desired, changed);
            Assert.Equal(desired, flag);
            Assert.False(InterlockedBoolean.TrySet(ref flag, desired));
            Assert.Equal(desired, flag);

            var shared = new InterlockedBoolean(initial);
            Assert.Equal(previous, shared.Exchange(desired));
            Assert.Equal(desired, shared.Value);
            Assert.False(shared.TrySet(desired));
            Assert.Equal(changed, shared.TrySet(initial));
            Assert.Equal(initial, shared.Value);
        }

        [Fact]
        public void Value_DefaultsToFalseAndSupportsAssignment()
        {
            var flag = new InterlockedBoolean();
            Assert.False(flag.Value);

            flag.Value = true;
            Assert.True(flag.Value);
            flag.Value = false;
            Assert.False(flag.Value);
        }

        [Fact]
        public async Task SharedFlag_ConcurrentWriters_ObserveEachTransitionOnce()
        {
            var flag = new InterlockedBoolean();
            int changed = 0;
            int previouslySet = 0;

            await ConcurrentCalls.RunAsync(ConcurrentCalls.CallCount, _ =>
            {
                if (flag.TrySet(true)) Interlocked.Increment(ref changed);
            });
            await ConcurrentCalls.RunAsync(ConcurrentCalls.CallCount, _ =>
            {
                if (flag.Exchange(false)) Interlocked.Increment(ref previouslySet);
            });

            Assert.Equal(1, changed);
            Assert.Equal(1, previouslySet);
            Assert.False(flag.Value);
        }

        [Fact]
        public void Switch_OnlySuccessfulTransitionsReturnTrue()
        {
            var gate = new InterlockedSwitch();

            Assert.False(gate.IsAcquired);
            Assert.False(gate.TryRelease());
            Assert.True(gate.TryAcquire());
            Assert.False(gate.TryAcquire());
            Assert.True(gate.IsAcquired);
            Assert.True(gate.TryRelease());
            Assert.False(gate.TryRelease());
            Assert.False(gate.IsAcquired);
            Assert.True(gate.TryAcquire());
        }

        [Fact]
        public async Task Switch_CompetingAcquireAndRelease_AdmitsOneCallerAtATime()
        {
            var gate = new InterlockedSwitch();
            int inside = 0;
            int acquisitions = 0;
            int releases = 0;

            await ConcurrentCalls.RunAsync(ConcurrentCalls.CallCount, _ =>
            {
                if (!gate.TryAcquire()) return;

                int concurrent = Interlocked.Increment(ref inside);
                Interlocked.Increment(ref acquisitions);
                Interlocked.Decrement(ref inside);
                if (gate.TryRelease()) Interlocked.Increment(ref releases);
                Assert.Equal(1, concurrent);
            });

            Assert.True(acquisitions > 0);
            Assert.Equal(acquisitions, releases);
            Assert.False(gate.IsAcquired);
        }

        [Fact]
        public async Task Switch_ConcurrentAttempts_HaveOneWinnerPerTransition()
        {
            var gate = new InterlockedSwitch();
            int acquisitions = 0;
            int releases = 0;

            await ConcurrentCalls.RunAsync(ConcurrentCalls.CallCount, _ =>
            {
                if (gate.TryAcquire()) Interlocked.Increment(ref acquisitions);
            });

            Assert.Equal(1, acquisitions);
            Assert.True(gate.IsAcquired);

            await ConcurrentCalls.RunAsync(ConcurrentCalls.CallCount, _ =>
            {
                if (gate.TryRelease()) Interlocked.Increment(ref releases);
            });

            Assert.Equal(1, releases);
            Assert.False(gate.IsAcquired);
        }
    }
}
