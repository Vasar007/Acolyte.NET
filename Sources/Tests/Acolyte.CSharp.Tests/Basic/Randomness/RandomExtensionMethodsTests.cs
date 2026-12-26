#pragma warning disable CS0618 // The obsolete members work until version 5.0.

using System;
using System.Collections.Generic;
using Acolyte.Basic.Randomness;
using Acolyte.Tests.Helpers.Stubs.Randomness;
using Xunit;

namespace Acolyte.Tests.Basic.Randomness;

public sealed class RandomExtensionMethodsTests
{
    private const int Seed = 42;
    private const float FiniteBound = 1f;
    private const float MissingBound = float.NaN;
    private const string SourceName = "random";
    private const string MinimumName = "minValue";
    private const string MaximumName = "maxValue";

    public RandomExtensionMethodsTests()
    {
    }

    [Fact]
    public void NextInt64_ZeroMaximum_KeepsTheExclusiveUpperBoundContract()
    {
        var random = new Random();

        Assert.Throws<ArgumentOutOfRangeException>(MaximumName, () => RandomExtensionMethods.NextInt64(random, 0));
        Assert.Throws<ArgumentOutOfRangeException>(MaximumName, () => StaticRandom.NextInt64(0));
    }

    [Fact]
    public void NextInt64_NullRandom_ReportsTheParameterName()
    {
        Assert.Throws<ArgumentNullException>(SourceName, () => RandomExtensionMethods.NextInt64(null!));
        Assert.Throws<ArgumentNullException>(SourceName, () => RandomExtensionMethods.NextInt64(null!, 1));
    }

    [Fact]
    public void RandomRanges_EqualBounds_KeepTheUpperArgumentAndActualValue()
    {
        var random = new Random(Seed);
        const int bound = 1;

        var error = Assert.Throws<ArgumentOutOfRangeException>(MaximumName, () => random.NextDecimal(bound, bound));
        Assert.Equal((decimal) bound, error.ActualValue);
        Assert.Throws<ArgumentOutOfRangeException>(MaximumName, () => random.NextDouble(bound, bound));
        Assert.Throws<ArgumentOutOfRangeException>(MaximumName, () => random.NextSingle(bound, bound));
    }

    [Theory]
    [ClassData(typeof(NonFiniteBoundCases<float>))]
    public void NextSingle_NonFiniteBound_ReportsFirstInvalidArgumentWithoutSampling(float invalid)
    {
        var random = new Random(Seed);

        AssertInvalidBound(MinimumName, invalid, () => random.NextSingle(invalid, FiniteBound));
        AssertInvalidBound(MaximumName, invalid, () => random.NextSingle(FiniteBound, invalid));
        AssertInvalidBound(MinimumName, invalid, () => random.NextSingle(invalid, invalid));
        AssertInvalidBound(MaximumName, invalid, () => random.NextSingle(invalid));

        Assert.Equal(new Random(Seed).NextDouble(), random.NextDouble());
    }

    [Theory]
    [ClassData(typeof(NonFiniteBoundCases<double>))]
    public void NextDouble_NonFiniteBound_ReportsFirstInvalidArgumentWithoutSampling(double invalid)
    {
        var random = new Random(Seed);

        AssertInvalidBound(MinimumName, invalid, () => random.NextDouble(invalid, FiniteBound));
        AssertInvalidBound(MaximumName, invalid, () => random.NextDouble(FiniteBound, invalid));
        AssertInvalidBound(MinimumName, invalid, () => random.NextDouble(invalid, invalid));
        AssertInvalidBound(MaximumName, invalid, () => random.NextDouble(invalid));

        Assert.Equal(new Random(Seed).NextDouble(), random.NextDouble());
    }

    [Fact]
    public void RandomRanges_NullSourceAndNaN_ReportsTheSourceFirst()
    {
        Assert.Throws<ArgumentNullException>(
            SourceName,
            () => RandomExtensionMethods.NextSingle(null!, MissingBound, MissingBound)
        );
        Assert.Throws<ArgumentNullException>(
            SourceName,
            () => RandomExtensionMethods.NextDouble(null!, MissingBound, MissingBound)
        );
    }

    [Fact]
    public void StaticRandom_NonFiniteBounds_ReportsTheInvalidArgument()
    {
        const float minimum = float.NegativeInfinity;

        AssertInvalidBound(MinimumName, minimum, () => StaticRandom.NextSingle(minimum, FiniteBound));
        AssertInvalidBound(MinimumName, (double) minimum, () => StaticRandom.NextDouble(minimum, FiniteBound));
        AssertInvalidBound(MaximumName, MissingBound, () => StaticRandom.NextSingle(MissingBound));
        AssertInvalidBound(MaximumName, (double) MissingBound, () => StaticRandom.NextDouble(MissingBound));
    }

    [Fact]
    public void ThreadSafeRandom_NaNBounds_LeaveTheSequenceUntouched()
    {
        var random = new ThreadSafeRandom(Seed);

        AssertInvalidBound(MinimumName, MissingBound, () => random.NextSingle(MissingBound, FiniteBound));
        AssertInvalidBound(MaximumName, (double) MissingBound, () => random.NextDouble(FiniteBound, MissingBound));
        Assert.Equal(new ThreadSafeRandom(Seed).NextDouble(), random.NextDouble());
    }

    [Fact]
    public void NextDecimal_NullSource_ReportsTheParameterName()
    {
        // Call the extension directly to exercise its runtime null guard.
        Assert.Throws<ArgumentNullException>(SourceName, () => RandomExtensionMethods.NextDecimal(null!, 0m, 1m));
    }

    [Fact]
    public void NextDecimal_NullSourceAndInvalidBounds_ReportsTheSourceFirst()
    {
        const decimal bound = 0m;

        Assert.Throws<ArgumentNullException>(SourceName, () => RandomExtensionMethods.NextDecimal(null!, bound));
        Assert.Throws<ArgumentNullException>(SourceName, () => RandomExtensionMethods.NextDecimal(null!, bound, bound));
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
            Assert.Throws<ArgumentNullException>(SourceName, action);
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
            Assert.Throws<ArgumentNullException>(SourceName, action);
        }
    }

    #endregion

    #region Helper Methods

    private static void AssertInvalidBound<T>(string name, T expected, Action draw) where T : struct
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(name, draw);
        Assert.Equal(expected, Assert.IsType<T>(error.ActualValue));
    }

    private static void AssertSample<T>(string scenario, T expected, T actual) where T : struct, IEquatable<T>
    {
        Assert.True(expected.Equals(actual), $"{scenario}: expected {expected:R}, got {actual:R}.");
    }

    #endregion
}
