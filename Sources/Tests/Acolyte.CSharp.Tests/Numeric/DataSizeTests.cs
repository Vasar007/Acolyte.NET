using System;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using Acolyte.Numeric;
using Xunit;

namespace Acolyte.Tests.Numeric;

public sealed class DataSizeTests
{
    private const int BytesInKilobyte = 1000;
    private const int BytesInKibibyte = 1024;

    public DataSizeTests()
    {
    }

    [Fact]
    public void From_Zero_EqualsTheDefaultSize()
    {
        Assert.Equal(default, DataSize.From(0, DataSizeUnit.Exbibyte));
        Assert.Equal(0, default(DataSize).Bytes);
    }

    [Fact]
    public void From_RoundedNegativeZero_EqualsTheDefaultSize()
    {
        decimal zero = decimal.Round(-0.4m);
        Assert.True(decimal.IsNegative(zero));
        Assert.Equal(default, DataSize.From(zero, DataSizeUnit.Byte));
    }

    [Fact]
    public void ToUnit_DecimalAndBinaryBoundaries_HaveDifferentScales()
    {
        var kilo = new DataSize(BytesInKilobyte);
        var kibi = new DataSize(BytesInKibibyte);
        Assert.Equal(1m, kilo.ToUnit(DataSizeUnit.Kilobyte));
        Assert.Equal(0.9765625m, kilo.ToUnit(DataSizeUnit.Kibibyte));
        Assert.Equal(1.024m, kibi.ToUnit(DataSizeUnit.Kilobyte));
        Assert.Equal(1m, kibi.ToUnit(DataSizeUnit.Kibibyte));
    }

    [Fact]
    public void From_OneUnit_UsesTheExpectedByteCount()
    {
        long decimalBytes = 1;
        long binaryBytes = 1;
        foreach (var unit in Enum.GetValues<DataSizeUnit>())
        {
            if (unit == DataSizeUnit.Byte)
            {
                Assert.Equal(1, DataSize.From(1, unit).Bytes);
            }
            else if (unit <= DataSizeUnit.Exabyte)
            {
                decimalBytes *= BytesInKilobyte;
                Assert.Equal(decimalBytes, DataSize.From(1, unit).Bytes);
            }
            else
            {
                binaryBytes *= BytesInKibibyte;
                Assert.Equal(binaryBytes, DataSize.From(1, unit).Bytes);
            }
        }
    }

    [Fact]
    public void From_LargestSize_RoundTripsThroughEveryUnit()
    {
        var size = new DataSize(long.MaxValue);
        foreach (var unit in Enum.GetValues<DataSizeUnit>())
        {
            Assert.Equal(size, DataSize.From(size.ToUnit(unit), unit));
        }
    }

    [Fact]
    public void From_FractionalBytes_RoundsOnceAfterScalingToTheNearestEvenByte()
    {
        const DataSizeUnit unit = DataSizeUnit.Kilobyte;
        Assert.Equal(2, DataSize.From(0.0015m, unit).Bytes);
        Assert.Equal(2, DataSize.From(0.0025m, unit).Bytes);
        Assert.Equal(3, DataSize.From(0.00251m, unit).Bytes);
    }

    [Fact]
    public void From_NegativeInput_RejectsEvenFractionsThatRoundToZero()
    {
        Assert.Throws<ArgumentOutOfRangeException>("bytes", () => new DataSize(-1));
        Assert.Throws<ArgumentOutOfRangeException>("value", () => DataSize.From(-0.1m, DataSizeUnit.Byte));
    }

    [Fact]
    public void From_JustBelowHalfAByte_DoesNotRoundTwice()
    {
        const decimal exbibytes = 1.0000000000000000047704895589m;
        Assert.Equal(1_152_921_504_606_846_981, DataSize.From(exbibytes, DataSizeUnit.Exbibyte).Bytes);
    }

    [Fact]
    public void From_JustAboveHalfAByte_DoesNotRoundTwice()
    {
        const decimal exbibytes = 1.0000000000000000004336808690m;
        Assert.Equal(1_152_921_504_606_846_977, DataSize.From(exbibytes, DataSizeUnit.Exbibyte).Bytes);
    }

    [Fact]
    public void From_Overflow_RejectsBothByteAndDecimalOverflow()
    {
        const decimal limit = long.MaxValue;
        Assert.Equal(long.MaxValue, DataSize.From(limit + 0.4m, DataSizeUnit.Byte).Bytes);
        Assert.Throws<OverflowException>(() => DataSize.From(limit + 0.5m, DataSizeUnit.Byte));
        Assert.Throws<OverflowException>(() => DataSize.From(decimal.MaxValue, DataSizeUnit.Exbibyte));
    }

    [Fact]
    public void UnknownUnit_ThrowsInBothDirections()
    {
        const DataSizeUnit unit = (DataSizeUnit) (-1);
        Assert.Throws<ArgumentOutOfRangeException>("unit", () => DataSize.From(0, unit));
        Assert.Throws<ArgumentOutOfRangeException>("unit", () => default(DataSize).ToUnit(unit));
    }

    [Theory]
    [InlineData(0L)]
    [InlineData(1536L)]
    [InlineData(long.MaxValue)]
    public void Json_RoundTrip_PreservesTheByteCount(long bytes)
    {
        string json = JsonSerializer.Serialize(new DataSize(bytes));

        var restored = JsonSerializer.Deserialize<DataSize>(json);

        Assert.Equal(bytes, restored.Bytes);
    }

    [Fact]
    public void Json_NegativeByteCount_IsRejected()
    {
        var json = new JsonObject { [nameof(DataSize.Bytes)] = -1L };

        Assert.Throws<ArgumentOutOfRangeException>("bytes", () => json.Deserialize<DataSize>());
    }

    [Fact]
    public void Compare_Sizes_UsesTheByteCount()
    {
        var small = new DataSize(999);
        var large = DataSize.From(1, DataSizeUnit.Kilobyte);
        var sameAsLarge = new DataSize(BytesInKilobyte);

        Assert.True(small < large);
        Assert.True(small <= large);
        Assert.True(large > small);
        Assert.True(large >= small);
        Assert.True(large <= sameAsLarge && large >= sameAsLarge);
        Assert.False(large < sameAsLarge || large > sameAsLarge);
        Assert.Equal([default, small, large], new[] { large, default, small }.Order());
        Assert.Equal(0, large.CompareTo(sameAsLarge));
        Assert.True(new DataSize(1L << 32).CompareTo(default) > 0);
        Assert.True(small.CompareTo(new DataSize(long.MaxValue)) < 0);
    }
}
