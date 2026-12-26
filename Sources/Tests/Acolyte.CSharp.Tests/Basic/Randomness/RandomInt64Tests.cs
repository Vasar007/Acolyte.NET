#pragma warning disable CS0618 // The obsolete members work until version 5.0.

using System;
using System.Linq;
using System.Threading.Tasks;
using Acolyte.Basic.Randomness;
using Acolyte.Tests.Helpers.Stubs.Randomness;
using Xunit;

namespace Acolyte.Tests.Basic.Randomness;

public sealed class RandomInt64Tests
{
    private const int Limit = 1_000;
    private const long WideLimit = 1_000_000_000_000;
    private const int Seed = 42;

    public RandomInt64Tests()
    {
    }

    [Fact]
    public void NextInt64_SameSeed_KeepsTheSequenceOfEarlierVersions()
    {
        // Callers can store a seed to repeat a sequence later.
        var random = new Random(Seed);

        long[] values = Enumerable.Range(0, 4)
            .Select(_ => RandomExtensionMethods.NextInt64(random, -WideLimit, WideLimit))
            .ToArray();

        Assert.Equal(new[] { 566363031358, 422508541593, -988963100817, 372738186094 }, values);
    }

    [Fact]
    public void NextInt64_ClassWithItsOwnBytes_UsesTheOverride()
    {
        var random = new FixedBytesRandom(1);

        // Eight bytes with the value one give this number.
        Assert.Equal(0x0101010101010101 % Limit, RandomExtensionMethods.NextInt64(random, Limit));
        Assert.Equal(1, random.Calls);
    }

    [Fact]
    public void NextInt64_NumberAboveTheLastWholeRange_IsDrawnAgain()
    {
        // The largest numbers do not fill the range one more time. Their use makes small results more frequent.
        var random = new FixedBytesRandom(byte.MaxValue, 1);

        Assert.Equal(0x0101010101010101 % Limit, RandomExtensionMethods.NextInt64(random, Limit));
        Assert.Equal(2, random.Calls);
    }

    [Fact]
    public void StaticRandom_SeveralThreads_ReturnsValuesInTheRange()
    {
        // Parallel calls can damage the state of an ordinary generator. Then it returns only zeros.
        const int calls = 20_000;
        var zeros = new int[8];

        Parallel.For(0, zeros.Length, worker =>
        {
            for (int i = 0; i < calls; ++i)
            {
                int value = StaticRandom.Next(Limit);
                Assert.InRange(value, 0, Limit - 1);
                if (value == 0) ++zeros[worker];
            }
        });

        Assert.All(zeros, count => Assert.InRange(count, 0, calls / 10));
    }
}
