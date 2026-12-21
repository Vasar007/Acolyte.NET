using System;
using System.Numerics;

namespace Acolyte.Numeric;

/// <summary>
/// A nonnegative count of whole bytes. The default value is zero bytes.
/// </summary>
public readonly record struct DataSize
{
    /// <summary>
    /// Gets the exact number of bytes.
    /// </summary>
    public long Bytes { get; }

    /// <summary>
    /// Creates a size from a nonnegative byte count.
    /// </summary>
    public DataSize(long bytes)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(bytes);
        Bytes = bytes;
    }

    /// <summary>
    /// Rounds to the nearest byte. At a midpoint, the even byte count wins.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The value is negative or the unit is unknown.
    /// </exception>
    /// <exception cref="OverflowException">
    /// The rounded byte count exceeds <see cref="long.MaxValue" />.
    /// </exception>
    public static DataSize From(decimal value, DataSizeUnit unit)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(value, 0m);
        long factor = BytesPerUnit(unit);
        decimal bytes = value * factor;
        if (bytes % 1m != 0.5m)
        {
            return new DataSize((long) decimal.Round(bytes, MidpointRounding.ToEven));
        }

        // Decimal multiplication can round a nearby fraction to an apparent midpoint.
        Span<int> bits = stackalloc int[4];
        decimal.GetBits(value, bits);
        var coefficient = new decimal(bits[0], bits[1], bits[2], false, 0);
        var denominator = BigInteger.Pow(10, value.Scale);
        var numerator = (BigInteger) coefficient * factor;
        var whole = BigInteger.DivRem(numerator, denominator, out var remainder);
        int comparison = (2 * remainder).CompareTo(denominator);
        if (comparison > 0 || (comparison == 0 && !whole.IsEven))
        {
            ++whole;
        }

        return new DataSize((long) whole);
    }

    /// <summary>
    /// Returns the size in the specified unit with decimal precision.
    /// </summary>
    public decimal ToUnit(DataSizeUnit unit)
    {
        return (decimal) Bytes / BytesPerUnit(unit);
    }

    private static long BytesPerUnit(DataSizeUnit unit) => unit switch
    {
        DataSizeUnit.Byte => 1,
        DataSizeUnit.Kilobyte => 1_000,
        DataSizeUnit.Megabyte => 1_000_000,
        DataSizeUnit.Gigabyte => 1_000_000_000,
        DataSizeUnit.Terabyte => 1_000_000_000_000,
        DataSizeUnit.Petabyte => 1_000_000_000_000_000,
        DataSizeUnit.Exabyte => 1_000_000_000_000_000_000,
        DataSizeUnit.Kibibyte => 1L << 10,
        DataSizeUnit.Mebibyte => 1L << 20,
        DataSizeUnit.Gibibyte => 1L << 30,
        DataSizeUnit.Tebibyte => 1L << 40,
        DataSizeUnit.Pebibyte => 1L << 50,
        DataSizeUnit.Exbibyte => 1L << 60,
        _ => throw new ArgumentOutOfRangeException(nameof(unit), unit, "Unknown data size unit."),
    };
}
