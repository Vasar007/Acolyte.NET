using System;
using System.Collections.Generic;
using Acolyte.Basic.Randomness;
using Acolyte.Tests.Helpers.Stubs.Randomness;
using Xunit;

namespace Acolyte.Tests.Basic.Randomness;

public sealed class RandomExtensionMethodsTests
{
    private const int Seed = 42;

    public RandomExtensionMethodsTests()
    {
    }

    [Fact]
    public void NextInt64_ZeroMaximum_KeepsTheExclusiveUpperBoundContract()
    {
        var random = new Random();

        Assert.Throws<ArgumentOutOfRangeException>("maxValue", () => RandomExtensionMethods.NextInt64(random, 0));
        Assert.Throws<ArgumentOutOfRangeException>("maxValue", () => StaticRandom.NextInt64(0));
    }

    [Fact]
    public void NextInt64_NullRandom_ReportsTheParameterName()
    {
        Assert.Throws<ArgumentNullException>("random", () => RandomExtensionMethods.NextInt64(null!));
        Assert.Throws<ArgumentNullException>("random", () => RandomExtensionMethods.NextInt64(null!, 1));
    }

    [Fact]
    public void RandomRanges_EqualBounds_KeepTheUpperArgumentAndActualValue()
    {
        var random = new Random(Seed);
        const int bound = 1;
        const string name = "maxValue";

        var error = Assert.Throws<ArgumentOutOfRangeException>(name, () => random.NextDecimal(bound, bound));
        Assert.Equal((decimal) bound, error.ActualValue);
        Assert.Throws<ArgumentOutOfRangeException>(name, () => random.NextDouble(bound, bound));
        Assert.Throws<ArgumentOutOfRangeException>(name, () => random.NextSingle(bound, bound));
    }

    [Fact]
    public void RandomRanges_NaNBound_PropagatesNaNAndConsumesOneSamplePerCall()
    {
        const float bound = 1f;
        const float missing = float.NaN;
        var random = new Random(Seed);
        var reference = new Random(Seed);

        Assert.True(float.IsNaN(random.NextSingle(bound, missing)));
        Assert.True(float.IsNaN(random.NextSingle(missing, bound)));
        Assert.True(float.IsNaN(random.NextSingle(missing, missing)));
        Assert.True(double.IsNaN(random.NextDouble(bound, missing)));
        Assert.True(double.IsNaN(random.NextDouble(missing, bound)));
        Assert.True(double.IsNaN(random.NextDouble(missing, missing)));

        const int calls = 6;
        for (int i = 0; i < calls; ++i) reference.NextDouble();
        Assert.Equal(reference.NextDouble(), random.NextDouble());
    }

    [Fact]
    public void NextDecimal_NullSource_ReportsTheParameterName()
    {
        // Call the extension directly to exercise its runtime null guard.
        Assert.Throws<ArgumentNullException>("random", () => RandomExtensionMethods.NextDecimal(null!, 0m, 1m));
    }

    #region NextSingle Tests

    [Theory]
    [ClassData(typeof(NextSingleBoundsCases))]
    public void NextSingle_WithBounds_ScalesSampleBelowUpperBound(
        string scenario, double sample, float min, float max, float expected)
    {
        // Arrange.
        var random = new FixedSampleRandom(sample);

        // Act.
        float actual = RandomExtensionMethods.NextSingle(random, min, max);

        // Assert.
        AssertSample(scenario, expected, actual);
    }

    [Fact]
    public void NextSingle_NearOneSample_ReturnsLargestFloatBelowOne()
    {
        // Arrange.
        var random = new FixedSampleRandom(RandomSamples.NearOne);

        // Act.
        float actual = RandomExtensionMethods.NextSingle(random);

        // Assert.
        Assert.Equal(0.99999994F, actual);
    }

    [Theory]
    [ClassData(typeof(NextSingleMaxValueCases))]
    public void NextSingle_MaxValueOnly_ScalesSampleFromZero(
        string scenario, double sample, float max, float expected)
    {
        // Arrange.
        var random = new FixedSampleRandom(sample);

        // Act.
        float actual = RandomExtensionMethods.NextSingle(random, max);

        // Assert.
        AssertSample(scenario, expected, actual);
    }

    [Fact]
    public void NextSingle_NullRandom_ThrowsArgumentNullException()
    {
        // Arrange.
        var actions = new List<Action>
        {
            () => RandomExtensionMethods.NextSingle(null!),
            () => RandomExtensionMethods.NextSingle(null!, 1.0F),
            () => RandomExtensionMethods.NextSingle(null!, 0.0F, 1.0F),
        };

        // Act & Assert.
        foreach (var action in actions)
        {
            Assert.Throws<ArgumentNullException>("random", action);
        }
    }

    #endregion

    #region NextDouble Tests

    [Theory]
    [ClassData(typeof(NextDoubleBoundsCases))]
    public void NextDouble_WithBounds_ScalesSampleBelowUpperBound(
        string scenario, double sample, double min, double max, double expected)
    {
        // Arrange.
        var random = new FixedSampleRandom(sample);

        // Act.
        double actual = RandomExtensionMethods.NextDouble(random, min, max);

        // Assert.
        AssertSample(scenario, expected, actual);
    }

    [Fact]
    public void NextDouble_MaxValueOnly_ReturnsMidpointFromZero()
    {
        // Arrange.
        var random = new FixedSampleRandom(RandomSamples.Half);

        // Act.
        double actual = RandomExtensionMethods.NextDouble(random, 10.0);

        // Assert.
        Assert.Equal(5.0, actual);
    }

    [Fact]
    public void NextDouble_NullRandom_ThrowsArgumentNullException()
    {
        // Arrange.
        var actions = new List<Action>
        {
            () => RandomExtensionMethods.NextDouble(null!, 1.0),
            () => RandomExtensionMethods.NextDouble(null!, 0.0, 1.0),
        };

        // Act & Assert.
        foreach (var action in actions)
        {
            Assert.Throws<ArgumentNullException>("random", action);
        }
    }

    #endregion

    #region Helper Methods

    private static void AssertSample<T>(string scenario, T expected, T actual) where T : struct, IEquatable<T>
    {
        Assert.True(expected.Equals(actual), $"{scenario}: expected {expected:R}, got {actual:R}.");
    }

    #endregion
}
