using System;

namespace Acolyte.Basic.Randomness;

/// <summary>
/// Thread-safe equivalent of System.Random, using just static methods.
/// If all you want is a source of random numbers, this is an easy class to
/// use. If you need to specify your own seeds (e.g. for reproducible sequences
/// of numbers), use <see cref="Random" />.
/// </summary>
[Obsolete("Use \"System.Random.Shared\" instead. This class will be removed in next major version.", error: false)]
public static class StaticRandom
{
    /// <summary>
    /// The shared instance supports calls from several threads without a common lock.
    /// </summary>
    private static readonly Random _random = Random.Shared;

    #region Standard Random Methods

    /// <inheritdoc cref="Random.Next()" />
    public static int Next()
    {
        return _random.Next();
    }

    /// <inheritdoc cref="Random.Next(int)" />
    public static int Next(int maxValue)
    {
        return _random.Next(maxValue);
    }

    /// <inheritdoc cref="Random.Next(int, int)" />
    public static int Next(int minValue, int maxValue)
    {
        return _random.Next(minValue, maxValue);
    }

    /// <inheritdoc cref="Random.NextDouble" />
    public static double NextDouble()
    {
        return _random.NextDouble();
    }

    /// <inheritdoc cref="Random.NextBytes(byte[])" />
    public static void NextBytes(byte[] buffer)
    {
        _random.NextBytes(buffer);
    }

    #endregion

    #region Extended Random Methods

    /// <summary>
    /// Returns a duration from zero up to but excluding <paramref name="maxValue" />.
    /// A zero maximum returns zero.
    /// </summary>
    /// <param name="maxValue">
    /// The exclusive maximum bound. It must not be negative.
    /// </param>
    /// <returns>
    /// A duration below the maximum. A zero maximum returns zero.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="maxValue" /> is negative.
    /// </exception>
    public static TimeSpan NextTimeSpan(TimeSpan maxValue)
    {
        return _random.NextTimeSpan(maxValue);
    }

    /// <summary>
    /// Returns a duration in ticks from <paramref name="minValue" /> (inclusive)
    /// to <paramref name="maxValue" /> (exclusive). Equal bounds return that value.
    /// </summary>
    /// <param name="minValue">
    /// The inclusive minimum bound.
    /// </param>
    /// <param name="maxValue">
    /// The exclusive maximum bound. It must not be less than <paramref name="minValue" />.
    /// </param>
    /// <returns>
    /// A duration in the requested range. Equal bounds return their common value.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="minValue" /> is greater than <paramref name="maxValue" />.
    /// </exception>
    public static TimeSpan NextTimeSpan(TimeSpan minValue, TimeSpan maxValue)
    {
        return _random.NextTimeSpan(minValue, maxValue);
    }

    /// <inheritdoc cref="RandomExtensionMethods.NextInt64(Random, long, long)" />
    public static long NextInt64(long minValue, long maxValue)
    {
        return RandomExtensionMethods.NextInt64(_random, minValue, maxValue);
    }

    /// <inheritdoc cref="RandomExtensionMethods.NextInt64(Random, long)" />
    public static long NextInt64(long maxValue)
    {
        return RandomExtensionMethods.NextInt64(_random, maxValue);
    }

    /// <inheritdoc cref="RandomExtensionMethods.NextInt64(Random)" />
    public static long NextInt64()
    {
        return RandomExtensionMethods.NextInt64(_random);
    }

    /// <inheritdoc cref="RandomExtensionMethods.NextSingle(Random, float, float)" />
    public static float NextSingle(float minValue, float maxValue)
    {
        return _random.NextSingle(minValue, maxValue);
    }

    /// <inheritdoc cref="RandomExtensionMethods.NextSingle(Random, float)" />
    public static float NextSingle(float maxValue)
    {
        return _random.NextSingle(maxValue);
    }

    /// <inheritdoc cref="RandomExtensionMethods.NextSingle(Random)" />
    public static float NextSingle()
    {
        return RandomExtensionMethods.NextSingle(_random);
    }

    /// <inheritdoc cref="RandomExtensionMethods.NextDouble(Random, double, double)" />
    public static double NextDouble(double minValue, double maxValue)
    {
        return _random.NextDouble(minValue, maxValue);
    }

    /// <inheritdoc cref="RandomExtensionMethods.NextDouble(Random, double)" />
    public static double NextDouble(double maxValue)
    {
        return _random.NextDouble(maxValue);
    }

    /// <inheritdoc cref="RandomExtensionMethods.NextFullRangeInt32(Random)" />
    public static int NextFullRangeInt32()
    {
        return _random.NextFullRangeInt32();
    }

    /// <inheritdoc cref="RandomExtensionMethods.NextDecimal(Random)" />
    public static decimal NextDecimal()
    {
        return _random.NextDecimal();
    }

    /// <inheritdoc cref="RandomExtensionMethods.NextDecimal(Random, decimal)" />
    public static decimal NextDecimal(decimal maxValue)
    {
        return _random.NextDecimal(maxValue);
    }

    /// <inheritdoc cref="RandomExtensionMethods.NextDecimal(Random, decimal, decimal)" />
    public static decimal NextDecimal(decimal minValue, decimal maxValue)
    {
        return _random.NextDecimal(minValue, maxValue);
    }

    #endregion
}
