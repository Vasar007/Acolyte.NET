using System;

namespace Acolyte.Basic.Randomness
{
    /// <summary>
    /// Represents a pseudo-random number generator, which is a device that produces
    /// a sequence of numbers that meet certain statistical requirements for randomness.
    /// This class is thread-safe.
    /// </summary>
    public sealed class ThreadSafeRandom : Random
    {
        // Random can call another virtual overload on this instance. The lock must allow reentry.
        private readonly object _lock = new();


        /// <inheritdoc cref="Random()" />
        public ThreadSafeRandom()
            : this(StaticRandom.Next())
        {
        }

        /// <inheritdoc cref="Random(int)" />
        public ThreadSafeRandom(
            int Seed)
            : base(Seed)
        {
        }

        #region Random Overridden Methods

        /// <inheritdoc cref="Random.Next()" />
        public override int Next()
        {
            lock (_lock)
            {
                return base.Next();
            }
        }

        /// <inheritdoc cref="Random.Next(int)" />
        public override int Next(int maxValue)
        {
            lock (_lock)
            {
                return base.Next(maxValue);
            }
        }

        /// <inheritdoc cref="Random.Next(int, int)" />
        public override int Next(int minValue, int maxValue)
        {
            lock (_lock)
            {
                return base.Next(minValue, maxValue);
            }
        }

        /// <inheritdoc />
        public override long NextInt64()
        {
            lock (_lock)
            {
                return base.NextInt64();
            }
        }

        /// <inheritdoc />
        public override long NextInt64(long maxValue)
        {
            lock (_lock)
            {
                return base.NextInt64(maxValue);
            }
        }

        /// <inheritdoc />
        public override long NextInt64(long minValue, long maxValue)
        {
            lock (_lock)
            {
                return base.NextInt64(minValue, maxValue);
            }
        }

        /// <inheritdoc />
        public override float NextSingle()
        {
            lock (_lock)
            {
                return base.NextSingle();
            }
        }

        /// <inheritdoc cref="Random.NextDouble" />
        public override double NextDouble()
        {
            lock (_lock)
            {
                return base.NextDouble();
            }
        }

        /// <inheritdoc cref="Random.NextBytes(byte[])" />
        public override void NextBytes(byte[] buffer)
        {
            lock (_lock)
            {
                base.NextBytes(buffer);
            }
        }

        /// <inheritdoc />
        public override void NextBytes(Span<byte> buffer)
        {
            lock (_lock)
            {
                base.NextBytes(buffer);
            }
        }

        #endregion
    }
}
