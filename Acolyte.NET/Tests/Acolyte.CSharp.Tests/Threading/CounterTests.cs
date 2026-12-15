using System;
using System.Threading.Tasks;
using Acolyte.Threading;
using Xunit;

namespace Acolyte.Tests.Threading
{
    public sealed class CounterTests
    {
        private const int Count = ConcurrentCalls.CallCount;
        private const int Addend = 3;
        private const int Subtrahend = 2;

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
            var beforeIncrement = new long[Count];
            var beforeDecrement = new long[Count];

            // Act.
            await ConcurrentCalls.RunAsync(
                Count,
                i =>
                {
                    beforeIncrement[i] = increasing.ExchangeIncrement();
                    beforeDecrement[i] = decreasing.ExchangeDecrement();
                    sum.Add(Addend);
                    difference.Subtract(Subtrahend);
                }
            );

            // Assert.
            Assert.Equal(Count, increasing.Value);
            Assert.Equal(-Count, decreasing.Value);
            Assert.Equal(Addend * Count, sum.Value);
            Assert.Equal(-Subtrahend * Count, difference.Value);
            AssertExchangeResults(beforeIncrement, beforeDecrement);
        }

        [Fact]
        public void CounterInt32_AtTheLimits_ReturnsTheOldValueAndWrapsInPlace()
        {
            // Arrange.
            const int maximum = int.MaxValue;
            const int minimum = int.MinValue;
            var counter = new CounterInt32(maximum);

            // Act & Assert.
            Assert.Equal(maximum, counter.ExchangeIncrement());
            Assert.Equal(minimum, counter.ExchangeDecrement());
            Assert.Equal(maximum, counter.Value);
            Assert.Same(counter, counter + 1);
            Assert.Equal(minimum, counter.Value);
            Assert.Same(counter, counter - minimum);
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
            var beforeIncrement = new long[Count];
            var beforeDecrement = new long[Count];

            // Act.
            await ConcurrentCalls.RunAsync(
                Count,
                i =>
                {
                    beforeIncrement[i] = increasing.ExchangeIncrement();
                    beforeDecrement[i] = decreasing.ExchangeDecrement();
                    sum.Add(Addend);
                    difference.Subtract(Subtrahend);
                }
            );

            // Assert.
            Assert.Equal(Count, increasing.Value);
            Assert.Equal(-Count, decreasing.Value);
            Assert.Equal(Addend * Count, sum.Value);
            Assert.Equal(-Subtrahend * Count, difference.Value);
            AssertExchangeResults(beforeIncrement, beforeDecrement);
        }

        [Fact]
        public void CounterInt64_AtTheLimits_ReturnsTheOldValueAndWrapsInPlace()
        {
            // Arrange.
            const long maximum = long.MaxValue;
            const long minimum = long.MinValue;
            var counter = new CounterInt64(maximum);

            // Act & Assert.
            Assert.Equal(maximum, counter.ExchangeIncrement());
            Assert.Equal(minimum, counter.ExchangeDecrement());
            Assert.Equal(maximum, counter.Value);
            Assert.Same(counter, counter + 1);
            Assert.Equal(minimum, counter.Value);
            Assert.Same(counter, counter - minimum);
            Assert.Equal(0, counter.Value);
        }

        #region Helper Methods

        private static void AssertExchangeResults(long[] beforeIncrement, long[] beforeDecrement)
        {
            Array.Sort(beforeIncrement);
            Array.Sort(beforeDecrement);
            for (int i = 0; i < Count; ++i)
            {
                Assert.Equal(i, beforeIncrement[i]);
                Assert.Equal(-i, beforeDecrement[Count - 1 - i]);
            }
        }

        #endregion
    }
}
