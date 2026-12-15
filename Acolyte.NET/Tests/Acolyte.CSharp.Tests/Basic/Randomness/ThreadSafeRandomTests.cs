using System;
using System.Linq;
using System.Reflection;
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

        [Fact]
        public void ThreadSafeRandom_OverridesEveryPublicVirtualRandomMethod()
        {
            const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly;
            var methods = typeof(Random).GetMethods(flags).Where(method => method.IsVirtual);
            var overrides = typeof(ThreadSafeRandom).GetMethods(flags).Select(method => method.GetBaseDefinition());

            Assert.All(methods, method => Assert.Contains(method, overrides));
        }

        [Fact]
        public void StaticRandom_NextInt64_EqualBounds_RejectsTheMaximum()
        {
            const long bound = 5;

            Assert.Throws<ArgumentOutOfRangeException>("maxValue", () => StaticRandom.NextInt64(bound, bound));
            Assert.Throws<ArgumentOutOfRangeException>("maxValue", () => StaticRandom.NextInt64(0));
        }

        [Fact]
        public void NextInt64_ConcurrentCalls_ProduceTheSameValuesAsSerialCalls()
        {
            const int seed = 12345;
            const int count = 2048;
            var expected = new long[count];
            var actual = new long[count];
            var serial = new Random(seed);
            Random shared = new ThreadSafeRandom(seed);

            for (int i = 0; i < count; ++i)
            {
                expected[i] = serial.NextInt64();
            }
            Parallel.For(0, count, i => actual[i] = shared.NextInt64());

            Array.Sort(expected);
            Array.Sort(actual);
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void NextBytes_SpanAndOtherOverloads_PreserveTheSeededSequence()
        {
            const int seed = 12345;
            var expected = new Random(seed);
            Random actual = new ThreadSafeRandom(seed);
            Span<byte> expectedBytes = stackalloc byte[32];
            Span<byte> actualBytes = stackalloc byte[32];

            expected.NextBytes(expectedBytes);
            actual.NextBytes(actualBytes);

            Assert.Equal(expectedBytes, actualBytes);
            Assert.Equal(expected.NextSingle(), actual.NextSingle());
            Assert.Equal(expected.NextInt64(), actual.NextInt64());
            Assert.Equal(expected.NextInt64(42), actual.NextInt64(42));
            Assert.Equal(expected.NextInt64(-42, 42), actual.NextInt64(-42, 42));
        }

        #region Helper Methods

        private static string ReadSequence(Random random)
        {
            return $"{random.Next()} {random.Next()} {random.Next()} {random.Next()}";
        }

        #endregion
    }
}
