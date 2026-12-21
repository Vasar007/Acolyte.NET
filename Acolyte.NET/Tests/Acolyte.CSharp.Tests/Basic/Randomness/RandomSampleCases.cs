using System.Collections.Generic;
using System.Numerics;
using static Acolyte.Tests.Basic.Randomness.RandomSamples;

namespace Acolyte.Tests.Basic.Randomness;

internal static class RandomSamples
{
    public const double Zero = 0.0;
    public const double Half = 0.5;
    public const double NearOne = 0.9999999999999999;
}

internal abstract class BoundedSampleCases<T> : List<object[]> where T : struct
{
    protected record struct SampleCase(string Name, double Sample, T Min, T Max, T Expected);

    protected BoundedSampleCases()
    {
    }

    protected void AddCase(SampleCase row)
    {
        // xUnit v2 needs serializable arguments to list each row separately.
        Add([row.Name, row.Sample, row.Min, row.Max, row.Expected]);
    }
}

internal sealed class NonFiniteBoundCases<T> : List<object[]> where T : struct, IFloatingPointIeee754<T>
{
    public NonFiniteBoundCases()
    {
        Add([T.NaN]);
        Add([T.NegativeInfinity]);
        Add([T.PositiveInfinity]);
    }
}

internal sealed class NextSingleBoundsCases : BoundedSampleCases<float>
{
    public NextSingleBoundsCases()
    {
        const float positiveMin = 3.0F;
        const float adjacentMin = -1.0000001F;
        const float belowZero = -float.Epsilon;
        const float upper = float.MaxValue;
        float previous = float.BitDecrement(upper);

        AddCase(new("ZeroSample", Zero, Min: positiveMin, Max: 7.0F, Expected: positiveMin));
        AddCase(new("FullRangeMidpoint", Half, Min: float.MinValue, Max: upper, Expected: 0.0F));
        AddCase(new("AdjacentAtMaximum", NearOne, Min: previous, Max: upper, Expected: previous));
        AddCase(new("NegativeMidpoint", Half, Min: -8.0F, Max: -2.0F, Expected: -5.0F));
        AddCase(new("AdjacentNegativeBounds", NearOne, Min: adjacentMin, Max: -1.0F, Expected: adjacentMin));
        AddCase(new("ZeroUpperBound", NearOne, Min: belowZero, Max: 0.0F, Expected: belowZero));
    }
}

internal sealed class NextSingleMaxValueCases : List<object[]>
{
    public NextSingleMaxValueCases()
    {
        const float max = 2.0F;
        Add(["MidpointFromZero", Half, max, 1.0F]);
        Add(["RoundedUpperBound", NearOne, max, 1.9999999F]);
    }
}

internal sealed class NextDoubleBoundsCases : BoundedSampleCases<double>
{
    public NextDoubleBoundsCases()
    {
        const double positiveMin = 3.0;
        const double adjacentMin = -1.0000000000000002;
        const double belowZero = -double.Epsilon;
        const double upper = double.MaxValue;
        double previous = double.BitDecrement(upper);

        AddCase(new("ZeroSample", Zero, Min: positiveMin, Max: 7.0, Expected: positiveMin));
        AddCase(new("FullRangeMidpoint", Half, Min: double.MinValue, Max: upper, Expected: 0.0));
        AddCase(new("AdjacentAtMaximum", NearOne, Min: previous, Max: upper, Expected: previous));
        AddCase(new("RoundedUpperBound", NearOne, Min: 1.0, Max: 2.0, Expected: 1.9999999999999998));
        AddCase(new("AdjacentNegativeBounds", NearOne, Min: adjacentMin, Max: -1.0, Expected: adjacentMin));
        AddCase(new("ZeroUpperBound", NearOne, Min: belowZero, Max: 0.0, Expected: belowZero));
    }
}
