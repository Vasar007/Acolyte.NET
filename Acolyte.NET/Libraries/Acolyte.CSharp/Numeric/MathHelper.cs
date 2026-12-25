using System;
using Acolyte.Assertions;

namespace Acolyte.Numeric;

/// <summary>
/// Provides a set of useful mathematic methods.
/// </summary>
public static class MathHelper
{
    /// <summary>
    /// Expresses a quantity as a percentage of the total.
    /// </summary>
    /// <param name="current">The quantity to express.</param>
    /// <param name="total">The reference quantity.</param>
    /// <returns>The percentage truncated toward zero, or zero unless the total is positive.</returns>
    public static int Percent(int current, int total)
    {
        return total > 0
            ? (int) (current * 100.0 / total)
            : 0;
    }

    /// <summary>
    /// Expresses a quantity as a percentage of the total.
    /// </summary>
    /// <param name="current">The quantity to express.</param>
    /// <param name="total">The reference quantity.</param>
    /// <returns>The percentage truncated toward zero and limited to the range of <see cref="long" />, or zero unless the total is positive.</returns>
    public static long Percent(long current, long total)
    {
        return total > 0
            ? long.CreateSaturating((Int128) current * 100 / total)
            : 0;
    }

    /// <summary>
    /// Expresses a quantity as a percentage of the total.
    /// </summary>
    /// <param name="current">The quantity to express.</param>
    /// <param name="total">The reference quantity.</param>
    /// <returns>The percentage, or zero unless the total is positive.</returns>
    public static float Percent(float current, float total)
    {
        if (!(total > 0)) return 0;

        float scaled = current * 100.0f;
        return float.IsInfinity(scaled)
            ? (float) (current * 100.0 / total)
            : scaled / total;
    }

    /// <summary>
    /// Expresses a quantity as a percentage of the total.
    /// </summary>
    /// <param name="current">The quantity to express.</param>
    /// <param name="total">The reference quantity.</param>
    /// <returns>The percentage, or zero unless the total is positive.</returns>
    public static double Percent(double current, double total)
    {
        if (!(total > 0)) return 0;

        double scaled = current * 100.0;
        return double.IsInfinity(scaled)
            ? current / total * 100.0
            : scaled / total;
    }

    /// <summary>
    /// Expresses a quantity as a percentage of the total.
    /// </summary>
    /// <param name="current">The quantity to express.</param>
    /// <param name="total">The reference quantity.</param>
    /// <returns>The percentage, or zero unless the total is positive.</returns>
    /// <exception cref="OverflowException">An intermediate value or the result exceeds the decimal range.</exception>
    public static decimal Percent(decimal current, decimal total)
    {
        return total > 0
            ? (current * 100.0M / total)
            : 0;
    }

    /// <summary>
    /// Tests whether all characters are Unicode numbers.
    /// </summary>
    /// <param name="str">The text to examine.</param>
    /// <returns><see langword="true"/> for an empty string or a string of numeric characters.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="str"/> is null.</exception>
    public static bool IsNumeric(string str)
    {
        str.ThrowIfNull();

        foreach (char ch in str)
        {
            if (!char.IsNumber(ch)) return false;
        }

        return true;
    }

    /// <summary>
    /// Interpolates or extrapolates along a straight line.
    /// </summary>
    /// <param name="a">The first endpoint.</param>
    /// <param name="b">The second endpoint.</param>
    /// <param name="t">The position along the line. The method does not clamp this value.</param>
    /// <returns>The result of <c>a + t * (b - a)</c>. Widely different magnitudes can cause a loss of precision.</returns>
    public static double LinearInterpolation(double a, double b, double t)
    {
        return a + t * (b - a);
    }

    /// <summary>
    /// Counts the decimal digits of an integer.
    /// </summary>
    /// <param name="value">A nonnegative integer.</param>
    /// <returns>The number of digits. Zero has one digit.</returns>
    /// <exception cref="NotImplementedException"><paramref name="value"/> is negative.</exception>
    public static int NumberOfDigits(int value)
    {
        // TODO: calculate number of digits for negative numbers.
        if (value < 0)
        {
            throw new NotImplementedException(
                $"Cannot calculate number of digits for negative value '{value.ToString()}'."
            );
        }

        int numberOfDigits = 1;
        while (value >= 10)
        {
            value /= 10;
            ++numberOfDigits;
        }

        return numberOfDigits;
    }

    /// <summary>
    /// Converts a floating-point number to a decimal with special handling for NaN and extreme values.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <returns>The converted number, zero for NaN or the nearest bound for values beyond the decimal limits.</returns>
    public static decimal ToDecimalSafe(double number)
    {
        if (double.IsNaN(number))
            return 0.0M;

        // The conversion rounds both bounds away from zero, so they do not fit in a decimal.
        if (number <= (double) decimal.MinValue)
            return decimal.MinValue;

        if (number >= (double) decimal.MaxValue)
            return decimal.MaxValue;

        return (decimal) number;
    }

    /// <summary>
    /// Raises positive prices below one cent to one cent.
    /// </summary>
    /// <param name="price">The price in currency units.</param>
    /// <returns>The adjusted price. Zero and negative prices stay unchanged.</returns>
    public static decimal NormalizePricing(decimal price)
    {
        if (price == 0.0m)
            return price;

        if (0.0m < price && price < 0.01m)
            return 0.01m;

        return price;
    }

    /// <summary>
    /// Tests whether an integer is a power of two.
    /// </summary>
    /// <param name="value">The integer to test.</param>
    /// <returns><see langword="true"/> for a power of two. A negative value gives <see langword="false"/>.</returns>
    [Obsolete("Use \"sbyte.IsPow2\" instead. This method will be removed in next major version.", error: false)]
    public static bool IsPowerOf2(sbyte value) => value != 0 && ((value - 1) & value) == 0;
    /// <summary>
    /// Tests whether an integer is a power of two.
    /// </summary>
    /// <param name="value">The integer to test.</param>
    /// <returns><see langword="true"/> for a power of two. A negative value gives <see langword="false"/>.</returns>
    [Obsolete("Use \"short.IsPow2\" instead. This method will be removed in next major version.", error: false)]
    public static bool IsPowerOf2(short value) => value != 0 && ((value - 1) & value) == 0;
    /// <summary>
    /// Tests whether an integer is a power of two.
    /// </summary>
    /// <param name="value">The integer to test.</param>
    /// <returns><see langword="true"/> for a power of two. A negative value gives <see langword="false"/>.</returns>
    [Obsolete("Use \"int.IsPow2\" instead. This method will be removed in next major version.", error: false)]
    public static bool IsPowerOf2(int value) => int.IsPow2(value);
    /// <summary>
    /// Tests whether an integer is a power of two.
    /// </summary>
    /// <param name="value">The integer to test.</param>
    /// <returns><see langword="true"/> for a power of two. A negative value gives <see langword="false"/>.</returns>
    [Obsolete("Use \"long.IsPow2\" instead. This method will be removed in next major version.", error: false)]
    public static bool IsPowerOf2(long value) => long.IsPow2(value);
    /// <summary>
    /// Tests whether an integer is a power of two.
    /// </summary>
    /// <param name="value">The integer to test.</param>
    /// <returns><see langword="true"/> for a power of two.</returns>
    [Obsolete("Use \"byte.IsPow2\" instead. This method will be removed in next major version.", error: false)]
    public static bool IsPowerOf2(byte value) => value != 0 && ((value - 1) & value) == 0;
    /// <summary>
    /// Tests whether an integer is a power of two.
    /// </summary>
    /// <param name="value">The integer to test.</param>
    /// <returns><see langword="true"/> for a power of two.</returns>
    [Obsolete("Use \"ushort.IsPow2\" instead. This method will be removed in next major version.", error: false)]
    public static bool IsPowerOf2(ushort value) => value != 0 && ((value - 1) & value) == 0;
    /// <summary>
    /// Tests whether an integer is a power of two.
    /// </summary>
    /// <param name="value">The integer to test.</param>
    /// <returns><see langword="true"/> for a power of two.</returns>
    [Obsolete("Use \"uint.IsPow2\" instead. This method will be removed in next major version.", error: false)]
    public static bool IsPowerOf2(uint value) => value != 0 && ((value - 1) & value) == 0;
    /// <summary>
    /// Tests whether an integer is a power of two.
    /// </summary>
    /// <param name="value">The integer to test.</param>
    /// <returns><see langword="true"/> for a power of two.</returns>
    [Obsolete("Use \"ulong.IsPow2\" instead. This method will be removed in next major version.", error: false)]
    public static bool IsPowerOf2(ulong value) => value != 0 && ((value - 1) & value) == 0;
}
