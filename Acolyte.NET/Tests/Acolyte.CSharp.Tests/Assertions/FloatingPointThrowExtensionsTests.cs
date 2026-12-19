using System;
using Acolyte.Assertions;
using Xunit;

namespace Acolyte.Tests.Assertions;

public sealed class FloatingPointThrowExtensionsTests
{
    public FloatingPointThrowExtensionsTests()
    {
    }

    [Fact]
    public void ThrowIfNaN_ShouldRejectNaNAndAllowInfinity()
    {
        // Arrange.
        double[] readings = [double.NaN];

        // Act & Assert.
        var error = Assert.Throws<ArgumentOutOfRangeException>("readings[0]", () => readings[0].ThrowIfNaN());
        Assert.Equal(double.NaN, error.ActualValue);
        Assert.Equal(double.PositiveInfinity, double.PositiveInfinity.ThrowIfNaN());
        Assert.Equal(double.NegativeInfinity, double.NegativeInfinity.ThrowIfNaN());
    }

    [Fact]
    public void ThrowIfNaN_WithPayload_ShouldPreserveTheBitsAndName()
    {
        // Arrange.
        const long bits = -1;
        double sample = BitConverter.Int64BitsToDouble(bits);

        // Act.
        var error = Assert.Throws<ArgumentOutOfRangeException>("reading", () => sample.ThrowIfNaN("reading"));

        // Assert.
        Assert.Equal(bits, BitConverter.DoubleToInt64Bits(Assert.IsType<double>(error.ActualValue)));
        Assert.Throws<ArgumentOutOfRangeException>(null, () => sample.ThrowIfNaN(null));
        Assert.Throws<ArgumentOutOfRangeException>(nameof(sample), () => sample.ThrowIfNotFinite());
    }

    [Fact]
    public void ThrowIfInfinity_ShouldRejectBothSignsAndAllowNaN()
    {
        // Arrange.
        const float high = float.PositiveInfinity;
        const float low = float.NegativeInfinity;

        // Act & Assert.
        Assert.Throws<ArgumentOutOfRangeException>(nameof(high), () => high.ThrowIfInfinity());
        var error = Assert.Throws<ArgumentOutOfRangeException>("limit", () => low.ThrowIfInfinity("limit"));
        Assert.Equal(low, error.ActualValue);
        Assert.True(float.IsNaN(float.NaN.ThrowIfInfinity()));
    }

    [Fact]
    public void ThrowIfNotFinite_ShouldRejectNaNAndBothInfinities()
    {
        // Arrange.
        var missing = Half.NaN;

        // Act & Assert.
        var error = Assert.Throws<ArgumentOutOfRangeException>(nameof(missing), () => missing.ThrowIfNotFinite());
        Assert.Equal(missing, error.ActualValue);
        Assert.Throws<ArgumentOutOfRangeException>(null, () => Half.NegativeInfinity.ThrowIfNotFinite(null));
        Assert.Throws<ArgumentOutOfRangeException>("limit", () => Half.PositiveInfinity.ThrowIfNotFinite("limit"));
    }

    [Fact]
    public void FloatingPointGuards_ShouldPreserveFiniteValues()
    {
        // Arrange.
        const double finite = -double.MaxValue;

        // Act & Assert.
        Assert.Equal(finite, finite.ThrowIfNaN().ThrowIfInfinity().ThrowIfNotFinite());
        Assert.Equal(float.Epsilon, float.Epsilon.ThrowIfNotFinite());
        Assert.True(double.IsNegative((-0.0).ThrowIfNotFinite()));
    }
}
