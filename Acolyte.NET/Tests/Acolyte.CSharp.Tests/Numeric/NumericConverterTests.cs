using Acolyte.Numeric;
using Xunit;

namespace Acolyte.Tests.Numeric;

public sealed class NumericConverterTests
{
    private const int Fallback = -123;
    private const ulong AboveUInt32 = 1UL << 32;

    [Fact]
    public void ConvertToInt32Safe_UInt32_UsesTheFallbackOnlyAboveTheLimit()
    {
        const uint limit = int.MaxValue;
        Assert.Equal(0, NumericConverter.ConvertToInt32Safe(0u, Fallback));
        Assert.Equal(int.MaxValue, NumericConverter.ConvertToInt32Safe(limit, Fallback));
        Assert.Equal(Fallback, NumericConverter.ConvertToInt32Safe(limit + 1, Fallback));
        Assert.Equal(int.MaxValue, NumericConverter.ConvertToInt32Safe(uint.MaxValue));
    }

    [Fact]
    public void ConvertToInt32Safe_UInt64_PreservesTheFullInputUntilTheRangeCheck()
    {
        const ulong limit = int.MaxValue;
        Assert.Equal(int.MaxValue, NumericConverter.ConvertToInt32Safe(limit, Fallback));
        Assert.Equal(Fallback, NumericConverter.ConvertToInt32Safe(limit + 1, Fallback));
        Assert.Equal(Fallback, NumericConverter.ConvertToInt32Safe(AboveUInt32, Fallback));
        Assert.Equal(int.MaxValue, NumericConverter.ConvertToInt32Safe(ulong.MaxValue));
    }

    [Fact]
    public void ConvertToInt64Safe_UInt64_UsesTheLongLimit()
    {
        const ulong limit = long.MaxValue;
        Assert.Equal((long) AboveUInt32, NumericConverter.ConvertToInt64Safe(AboveUInt32));
        Assert.Equal(long.MaxValue, NumericConverter.ConvertToInt64Safe(limit, Fallback));
        Assert.Equal(Fallback, NumericConverter.ConvertToInt64Safe(limit + 1, Fallback));
        Assert.Equal(long.MaxValue, NumericConverter.ConvertToInt64Safe(ulong.MaxValue));
    }
}
