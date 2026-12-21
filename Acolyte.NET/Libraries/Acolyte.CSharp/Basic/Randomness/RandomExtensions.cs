using System;
using System.Runtime.InteropServices;
using Acolyte.Assertions;

namespace Acolyte.Basic.Randomness
{
    /// <summary>
    /// Extensions method for <see cref="Random" /> class.
    /// </summary>
    /// <remarks>
    /// <see href="https://stackoverflow.com/a/13095144/8581036" />
    /// <see href="https://stackoverflow.com/a/28860710/8581036" />
    /// </remarks>
    public static class RandomExtensionMethods
    {
        /// <summary>
        /// Returns a duration from zero up to but excluding <paramref name="maxValue" />.
        /// A zero maximum returns zero.
        /// </summary>
        /// <param name="random">
        /// The random number generator.
        /// </param>
        /// <param name="maxValue">
        /// The exclusive maximum bound. It must not be negative.
        /// </param>
        /// <returns>
        /// A duration below the maximum. A zero maximum returns zero.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="random" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="maxValue" /> is negative.
        /// </exception>
        public static TimeSpan NextTimeSpan(this Random random, TimeSpan maxValue)
        {
            random.ThrowIfNull();
            return TimeSpan.FromTicks(random.NextInt64(maxValue.Ticks));
        }

        /// <summary>
        /// Returns a duration in ticks from <paramref name="minValue" /> (inclusive)
        /// to <paramref name="maxValue" /> (exclusive). Equal bounds return that value.
        /// </summary>
        /// <param name="random">
        /// The random number generator.
        /// </param>
        /// <param name="minValue">
        /// The inclusive minimum bound.
        /// </param>
        /// <param name="maxValue">
        /// The exclusive maximum bound. It must not be less than <paramref name="minValue" />.
        /// </param>
        /// <returns>
        /// A duration in the requested range. Equal bounds return their common value.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="random" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="minValue" /> is greater than <paramref name="maxValue" />.
        /// </exception>
        public static TimeSpan NextTimeSpan(this Random random, TimeSpan minValue, TimeSpan maxValue)
        {
            random.ThrowIfNull();
            return TimeSpan.FromTicks(random.NextInt64(minValue.Ticks, maxValue.Ticks));
        }

        /// <summary>
        /// Returns a random long number from <paramref name="minValue" /> (inclusive) to
        /// <paramref name="maxValue" /> (exclusive).
        /// </summary>
        /// <param name="random">The given random instance.</param>
        /// <param name="minValue">The inclusive minimum bound.</param>
        /// <param name="maxValue">
        /// The exclusive maximum bound. Must be greater than <paramref name="minValue" />.
        /// </param>
        /// <returns>A random long number from min (inclusive) to max (exclusive).</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="random" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="maxValue" /> is less or equal to <paramref name="minValue" />.
        /// </exception>
        public static long NextInt64(this Random random, long minValue, long maxValue)
        {
            random.ThrowIfNull();

            if (maxValue <= minValue)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(maxValue), maxValue,
                    $"{nameof(maxValue)} ({maxValue.ToString()}) must be greater than " +
                    $"{nameof(minValue)} ({minValue.ToString()})."
                );
            }

            // Working with unsigned long.
            // So, that modulo works correctly with values > long.MaxValue.
            ulong uRange = (ulong) (maxValue - minValue);

            // Prevent a modulo bias; see https://stackoverflow.com/a/10984975/238419
            // for more information.
            // In the worst case, the expected number of calls is 2 (though usually it's
            // much closer to 1) so this loop doesn't really hurt performance at all.
            ulong ulongRand;
            do
            {
                var buf = new byte[8];
                random.NextBytes(buf);
                ulongRand = (ulong) BitConverter.ToInt64(buf, 0);
            }
            while (ulongRand > ulong.MaxValue - ((ulong.MaxValue % uRange) + 1) % uRange);

            return (long) (ulongRand % uRange) + minValue;
        }

        /// <summary>
        /// Returns a random non-negative long that is less than <paramref name="maxValue" />.
        /// </summary>
        /// <param name="random">The given random instance.</param>
        /// <param name="maxValue">The exclusive maximum bound. Must be greater than 0.</param>
        /// <returns>A random long number from 0 (inclusive) to max (exclusive).</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="random" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="maxValue" /> is less or equal to 0.
        /// </exception>
        public static long NextInt64(this Random random, long maxValue)
        {
            return NextInt64(random, minValue: 0L, maxValue);
        }

        /// <summary>
        /// Returns a random non-negative long number (except long.MaxValue, similar to
        /// random.Next()).
        /// </summary>
        /// <param name="random">The given random instance.</param>
        /// <returns>A random non-negative long number.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="random" /> is <see langword="null" />.
        /// </exception>
        public static long NextInt64(this Random random)
        {
            return NextInt64(random, minValue: 0L, long.MaxValue);
        }

        /// <summary>
        /// Returns a random floating-point number from <paramref name="minValue" /> (inclusive) to
        /// <paramref name="maxValue" /> (exclusive).
        /// </summary>
        /// <param name="random">The given random instance.</param>
        /// <param name="minValue">The inclusive minimum bound.</param>
        /// <param name="maxValue">
        /// The exclusive maximum bound. Must be greater than <paramref name="minValue" />.
        /// </param>
        /// <returns>A random floating-point from min (inclusive) to max (exclusive).</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="random" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="maxValue" /> is less or equal to <paramref name="minValue" />.
        /// </exception>
        public static float NextSingle(this Random random, float minValue, float maxValue)
        {
            random.ThrowIfNull();

            if (maxValue <= minValue)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(maxValue), maxValue,
                    $"{nameof(maxValue)} ({maxValue.ToString()}) must be greater than " +
                    $"{nameof(minValue)} ({minValue.ToString()})."
                );
            }

            float value = (float) ScaleSample(random.NextDouble(), minValue, maxValue);
            return value >= maxValue ? PreviousSingle(maxValue) : value;
        }

        /// <summary>
        /// Returns a random non-negative floating-point number that is less than
        /// <paramref name="maxValue" />.
        /// </summary>
        /// <param name="random">The given random instance.</param>
        /// <param name="maxValue">The exclusive maximum bound. Must be greater than 0.0F.</param>
        /// <returns>
        /// A random floating-point number from 0.0F (inclusive) to max (exclusive).
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="random" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="maxValue" /> is less or equal to 0.0F.
        /// </exception>
        public static float NextSingle(this Random random, float maxValue)
        {
            return random.NextSingle(minValue: 0.0F, maxValue);
        }

        /// <summary>
        /// Returns a random floating-point number that is greater than or equal to 0.0F,
        /// and less than 1.0F.
        /// </summary>
        /// <param name="random">The given random instance.</param>
        /// <returns>
        /// A random floating-point number from 0.0F (inclusive) to 1.0F (exclusive).
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="random" /> is <see langword="null" />.
        /// </exception>
        public static float NextSingle(this Random random)
        {
            return NextSingle(random, 0.0F, 1.0F);
        }

        /// <summary>
        /// Returns a random floating-point number from <paramref name="minValue" /> (inclusive) to
        /// <paramref name="maxValue" /> (exclusive).
        /// </summary>
        /// <param name="random">The given random instance.</param>
        /// <param name="minValue">The inclusive minimum bound.</param>
        /// <param name="maxValue">
        /// The exclusive maximum bound. Must be greater than <paramref name="minValue" />.
        /// </param>
        /// <returns>
        /// A random floating-point number from min (inclusive) to max (exclusive).
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="random" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="maxValue" /> is less or equal to <paramref name="minValue" />.
        /// </exception>
        public static double NextDouble(this Random random, double minValue, double maxValue)
        {
            random.ThrowIfNull();

            if (maxValue <= minValue)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(maxValue), maxValue,
                    $"{nameof(maxValue)} ({maxValue.ToString()}) must be greater than " +
                    $"{nameof(minValue)} ({minValue.ToString()})."
                );
            }

            // Compare the rounded result. An extended x86 intermediate can round up to maxValue.
            double value = (double) ScaleSample(random.NextDouble(), minValue, maxValue);
            return value >= maxValue ? PreviousDouble(maxValue) : value;
        }

        /// <summary>
        /// Returns a random non-negative floating-point number that is less than
        /// <paramref name="maxValue" />.
        /// </summary>
        /// <param name="random">The given random instance.</param>
        /// <param name="maxValue">The exclusive maximum bound. Must be greater than 0.0.</param>
        /// <returns>A random floating-point from 0.0 (inclusive) to max (exclusive).</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="random" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="maxValue" /> is less or equal to 0.0.
        /// </exception>
        public static double NextDouble(this Random random, double maxValue)
        {
            return random.NextDouble(minValue: 0.0, maxValue);
        }

        private static double ScaleSample(double sample, double minValue, double maxValue)
        {
            double range = maxValue - minValue;
            return double.IsInfinity(range)
                ? (1.0 - sample) * minValue + sample * maxValue
                : minValue + sample * range;
        }

        private static float PreviousSingle(float value)
        {
            if (value == 0.0F)
            {
                return -float.Epsilon;
            }

            var bits = new SingleBits { Value = value };
            bits.Bits += value < 0.0F ? 1 : -1;
            return bits.Value;
        }

        // .NET Standard 2.0 lacks BitConverter.SingleToInt32Bits.
        [StructLayout(LayoutKind.Explicit)]
        private struct SingleBits
        {
            [FieldOffset(0)]
            public float Value;

            [FieldOffset(0)]
            public int Bits;
        }

        private static double PreviousDouble(double value)
        {
            if (value == 0.0)
            {
                return -double.Epsilon;
            }

            long bits = BitConverter.DoubleToInt64Bits(value);
            return BitConverter.Int64BitsToDouble(bits + (value < 0.0 ? 1 : -1));
        }

        /// <summary>
        /// Returns an integer number with a random value across the entire range of
        /// possible values.
        /// </summary>
        /// <param name="random">The given random instance.</param>
        /// <returns>
        /// An integer value with a random number across the entire range of possible values.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="random" /> is <see langword="null" />.
        /// </exception>
        public static int NextFullRangeInt32(this Random random)
        {
            random.ThrowIfNull();

            int firstBits = random.Next(0, 1 << 4) << 28;
            int lastBits = random.Next(0, 1 << 28);
            return firstBits | lastBits;
        }

        /// <summary>
        /// Returns a random decimal from zero (inclusive) to one (exclusive).
        /// </summary>
        /// <param name="random">The given random instance.</param>
        /// <returns>
        /// A random floating-point number with (theoretical) uniform and discrete distribution.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="random" /> is <see langword="null" />.
        /// </exception>
        public static decimal NextDecimal(this Random random)
        {
            random.ThrowIfNull();

            decimal sample = decimal.One;
            // After ~200 million tries this never took more than one attempt but it is possible
            // to generate combinations of a, b, and c with the approach below resulting in
            // a sample >= 1.
            while (sample >= 1)
            {
                int a = random.NextFullRangeInt32();
                int b = random.NextFullRangeInt32();
                // The high bits of 0.9999999999999999999999999999m are 542101086.
                int c = random.Next(542101087);
                sample = new decimal(lo: a, mid: b, hi: c, isNegative: false, scale: 28);
            }
            return sample;
        }

        /// <summary>
        /// Returns a random floating-point number from <see cref="decimal.Zero" /> (inclusive) to
        /// <paramref name="maxValue" /> (exclusive).
        /// </summary>
        /// <param name="random">The given random instance.</param>
        /// <param name="maxValue">
        /// The exclusive maximum bound. Must be greater than <see cref="decimal.Zero" /> (0.0M).
        /// </param>
        /// <returns>
        /// A random floating-point number from min (inclusive) to max (exclusive).
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="random" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="maxValue" /> is less or equal to <see cref="decimal.Zero" /> (0.0M).
        /// </exception>
        /// <remarks>
        /// If the interval contains few representable decimal values,
        /// rounding can make some values more likely than others.
        /// The result is always less than <paramref name="maxValue" />.
        /// </remarks>
        public static decimal NextDecimal(this Random random, decimal maxValue)
        {
            return NextDecimal(random, minValue: decimal.Zero, maxValue);
        }

        /// <summary>
        /// Returns a random floating-point number from <paramref name="minValue" /> (inclusive) to
        /// <paramref name="maxValue" /> (exclusive).
        /// </summary>
        /// <param name="random">The given random instance.</param>
        /// <param name="minValue">The inclusive minimum bound.</param>
        /// <param name="maxValue">
        /// The exclusive maximum bound. Must be greater than <paramref name="minValue" />.
        /// </param>
        /// <returns>
        /// A random floating-point number from min (inclusive) to max (exclusive).
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="random" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="maxValue" /> is less or equal to <paramref name="minValue" />.
        /// </exception>
        /// <remarks>
        /// If the interval contains few representable decimal values,
        /// rounding can make some values more likely than others.
        /// The result is always less than <paramref name="maxValue" />.
        /// </remarks>
        public static decimal NextDecimal(this Random random, decimal minValue, decimal maxValue)
        {
            if (maxValue <= minValue)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(maxValue), maxValue,
                    $"{nameof(maxValue)} ({maxValue.ToString()}) must be greater than " +
                    $"{nameof(minValue)} ({minValue.ToString()})."
                );
            }

            decimal sample = random.NextDecimal();
            // Preserve seeded results unless the rounded terms can overflow their sum.
            bool atLimit = (maxValue == decimal.MaxValue && minValue > 0) ||
                (minValue == decimal.MinValue && maxValue < 0);
            decimal scaled = atLimit
                ? minValue + (maxValue - minValue) * sample
                : maxValue * sample + minValue * (1 - sample);

            if (scaled < maxValue)
            {
                return Math.Max(minValue, scaled);
            }

            // Increase the step until subtraction changes the rounded decimal.
            decimal step = 1e-28m;
            while (maxValue - step == maxValue)
            {
                step *= 10;
            }

            return Math.Max(minValue, maxValue - step);
        }
    }
}
