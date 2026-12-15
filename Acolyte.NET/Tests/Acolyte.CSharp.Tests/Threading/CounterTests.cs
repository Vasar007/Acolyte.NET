using System;
using System.Threading.Tasks;
using Acolyte.Threading;
using Xunit;

namespace Acolyte.Tests.Threading
{
    public sealed class CounterTests
    {
        private const int Count = 200_000;

        public CounterTests()
        {
        }

        [Fact]
        public async Task CounterInt32_ConcurrentUpdates_KeepEveryChange()
        {
            // Arrange.
            var increasing = new CounterInt32();
            var decreasing = new CounterInt32();
            var sum = new CounterInt32();
            var difference = new CounterInt32();
            var previous = new int[Count];
            var descending = new int[Count];

            // Act.
            await ConcurrentCalls.RunAsync(
                Count,
                i =>
                {
                    previous[i] = increasing.ExchangeIncrement();
                    descending[i] = decreasing.ExchangeDecrement();
                    sum.Add(3);
                    difference.Subtract(2);
                }
            );

            // Assert.
            Assert.Equal(Count, increasing.Value);
            Assert.Equal(-Count, decreasing.Value);
            Assert.Equal(3 * Count, sum.Value);
            Assert.Equal(-2 * Count, difference.Value);
            Array.Sort(previous);
            Array.Sort(descending);
            for (int i = 0; i < Count; ++i)
            {
                Assert.Equal(i, previous[i]);
                Assert.Equal(-i, descending[Count - 1 - i]);
            }
        }

        [Fact]
        public void CounterInt32_AtTheLimits_ReturnsTheOldValueAndWrapsInPlace()
        {
            // Arrange.
            var counter = new CounterInt32(int.MaxValue);

            // Act & Assert.
            Assert.Equal(int.MaxValue, counter.ExchangeIncrement());
            Assert.Equal(int.MinValue, counter.ExchangeDecrement());
            Assert.Equal(int.MaxValue, counter.Value);
            Assert.Same(counter, counter + 1);
            Assert.Equal(int.MinValue, counter.Value);
            Assert.Same(counter, counter - int.MinValue);
            Assert.Equal(0, counter.Value);
        }

        [Fact]
        public async Task CounterInt64_ConcurrentUpdates_KeepEveryChange()
        {
            // Arrange.
            var increasing = new CounterInt64();
            var decreasing = new CounterInt64();
            var sum = new CounterInt64();
            var difference = new CounterInt64();
            var previous = new long[Count];
            var descending = new long[Count];

            // Act.
            await ConcurrentCalls.RunAsync(
                Count,
                i =>
                {
                    previous[i] = increasing.ExchangeIncrement();
                    descending[i] = decreasing.ExchangeDecrement();
                    sum.Add(3);
                    difference.Subtract(2);
                }
            );

            // Assert.
            Assert.Equal(Count, increasing.Value);
            Assert.Equal(-Count, decreasing.Value);
            Assert.Equal(3 * Count, sum.Value);
            Assert.Equal(-2 * Count, difference.Value);
            Array.Sort(previous);
            Array.Sort(descending);
            for (int i = 0; i < Count; ++i)
            {
                Assert.Equal(i, previous[i]);
                Assert.Equal(-i, descending[Count - 1 - i]);
            }
        }

        [Fact]
        public void CounterInt64_AtTheLimits_ReturnsTheOldValueAndWrapsInPlace()
        {
            // Arrange.
            var counter = new CounterInt64(long.MaxValue);

            // Act & Assert.
            Assert.Equal(long.MaxValue, counter.ExchangeIncrement());
            Assert.Equal(long.MinValue, counter.ExchangeDecrement());
            Assert.Equal(long.MaxValue, counter.Value);
            Assert.Same(counter, counter + 1);
            Assert.Equal(long.MinValue, counter.Value);
            Assert.Same(counter, counter - long.MinValue);
            Assert.Equal(0, counter.Value);
        }
    }
}
