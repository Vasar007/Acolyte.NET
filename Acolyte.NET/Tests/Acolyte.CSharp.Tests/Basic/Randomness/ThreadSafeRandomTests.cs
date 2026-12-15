using System;
using System.Threading.Tasks;
using Acolyte.Basic.Randomness;
using Xunit;

namespace Acolyte.Tests.Basic.Randomness
{
    public sealed class ThreadSafeRandomTests
    {
        public ThreadSafeRandomTests()
        {
        }

        #region Constructor Tests

        [Fact]
        public void Constructor_ConcurrentBursts_DoNotRepeatTheSameSequenceOfSeeds()
        {
            // Arrange.
            const int burstCount = 64;
            var bursts = new string[burstCount];

            // Act.
            Parallel.For(0, burstCount, i =>
            {
                var first = new ThreadSafeRandom();
                var second = new ThreadSafeRandom();
                bursts[i] = $"{ReadSequence(first)} | {ReadSequence(second)}";
            });

            // Assert.
            Assert.Distinct(bursts);
        }

        [Fact]
        public void Constructor_ExplicitSeed_MatchesRandomWithTheSameSeed()
        {
            // Arrange.
            const int seed = 12345;
            var expected = ReadSequence(new Random(seed));

            // Act.
            var actual = ReadSequence(new ThreadSafeRandom(seed));

            // Assert.
            Assert.Equal(expected, actual);
        }

        #endregion

        #region Helper Methods

        private static string ReadSequence(Random random)
        {
            return $"{random.Next()} {random.Next()} {random.Next()} {random.Next()}";
        }

        #endregion
    }
}
