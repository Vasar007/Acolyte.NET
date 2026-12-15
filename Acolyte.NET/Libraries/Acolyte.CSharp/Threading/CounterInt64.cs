using System;
using System.Threading;

namespace Acolyte.Threading
{
    /// <summary>
    /// Provides atomic updates to a signed 64-bit counter.
    /// </summary>
    /// <remarks>
    /// Arithmetic wraps on overflow. A later read can reflect updates from other threads.
    /// </remarks>
    public sealed class CounterInt64 : IEquatable<CounterInt64>
    {
        private long _counter;

        /// <summary>
        /// Gets a snapshot of the current value with a volatile read.
        /// </summary>
        public long Value => Volatile.Read(ref _counter);


        /// <summary>
        /// Starts the counter at zero.
        /// </summary>
        public CounterInt64()
        {
            _counter = default;
        }

        /// <summary>
        /// Starts the counter at the specified value.
        /// </summary>
        /// <param name="startValue">The initial count.</param>
        public CounterInt64(long startValue)
        {
            _counter = startValue;
        }

        #region Object Overridden Methods

        /// <inheritdoc />
        public override string ToString()
        {
            return Value.ToString();
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            return HashCode.Combine(Value);
        }

        /// <inheritdoc />
        public override bool Equals(object? obj)
        {
            return Equals(obj as CounterInt64);
        }

        #endregion

        #region IEquatable<CounterInt64> Implementation

        /// <inheritdoc />
        public bool Equals(CounterInt64? other)
        {
            if (other is null) return false;

            if (ReferenceEquals(this, other)) return true;

            return Value.Equals(other.Value);
        }

        #endregion

        /// <summary>
        /// Determines whether two specified instances of <see cref="CounterInt64" /> are equal.
        /// </summary>
        /// <param name="left">Left hand side object to compare.</param>
        /// <param name="right">Right hand side object to compare.</param>
        /// <returns>
        /// <see langword="true" /> if values are memberwise equals; otherwise,
        /// <see langword="false" />.
        /// </returns>
        public static bool operator ==(CounterInt64? left, CounterInt64? right)
        {
            return Equals(left, right);
        }

        /// <summary>
        /// Determines whether two specified instances of <see cref="CounterInt64" /> are not equal.
        /// </summary>
        /// <param name="left">Left hand side object to compare.</param>
        /// <param name="right">Right hand side object to compare.</param>
        /// <returns>
        /// <see langword="true" /> if values are not memberwise equals; otherwise,
        /// <see langword="false" />.
        /// </returns>
        public static bool operator !=(CounterInt64? left, CounterInt64? right)
        {
            return !(left == right);
        }

        /// <summary>
        /// Atomically increments the counter by one.
        /// </summary>
        /// <returns>This counter after the atomic operation.</returns>
        public CounterInt64 Increment()
        {
            Interlocked.Increment(ref _counter);
            return this;
        }

        /// <summary>
        /// Atomically increments the counter by one.
        /// </summary>
        /// <returns>The count immediately before this increment.</returns>
        public long ExchangeIncrement()
        {
            return unchecked(Interlocked.Increment(ref _counter) - 1L);
        }

        /// <summary>
        /// Atomically decrements the counter by one.
        /// </summary>
        /// <returns>This counter after the atomic operation.</returns>
        public CounterInt64 Decrement()
        {
            Interlocked.Decrement(ref _counter);
            return this;
        }

        /// <summary>
        /// Atomically decrements the counter by one.
        /// </summary>
        /// <returns>The count immediately before this decrement.</returns>
        public long ExchangeDecrement()
        {
            return unchecked(Interlocked.Decrement(ref _counter) + 1L);
        }

        /// <summary>
        /// Atomically adds a signed amount to the counter.
        /// </summary>
        /// <param name="value">The amount to add.</param>
        /// <returns>This counter after the atomic operation.</returns>
        public CounterInt64 Add(long value)
        {
            Interlocked.Add(ref _counter, value);
            return this;
        }

        /// <summary>
        /// Atomically subtracts a signed amount from the counter.
        /// </summary>
        /// <param name="value">The amount to subtract.</param>
        /// <returns>This counter after the atomic operation.</returns>
        public CounterInt64 Subtract(long value)
        {
            Interlocked.Add(ref _counter, unchecked(-value));
            return this;
        }

        /// <summary>
        /// Atomically sets the counter to zero.
        /// </summary>
        /// <returns>This counter after the atomic operation.</returns>
        public CounterInt64 Reset()
        {
            return Reset(default);
        }

        /// <summary>
        /// Atomically replaces the count.
        /// </summary>
        /// <param name="value">The new count.</param>
        /// <returns>This counter after the atomic operation.</returns>
        public CounterInt64 Reset(long value)
        {
            Interlocked.Exchange(ref _counter, value);
            return this;
        }

        /// <summary>
        /// Reads the counter as a signed 64-bit integer.
        /// </summary>
        /// <param name="counter">The counter to read.</param>
        /// <returns>The value at the time of the read.</returns>
        public static implicit operator long(CounterInt64 counter)
        {
            return counter.Value;
        }

        /// <summary>
        /// Atomically increments the counter by one.
        /// </summary>
        /// <param name="counter">The counter to update in place.</param>
        /// <returns>This counter after the atomic operation.</returns>
        public static CounterInt64 operator ++(CounterInt64 counter)
        {
            return counter.Increment();
        }

        /// <summary>
        /// Atomically decrements the counter by one.
        /// </summary>
        /// <param name="counter">The counter to update in place.</param>
        /// <returns>This counter after the atomic operation.</returns>
        public static CounterInt64 operator --(CounterInt64 counter)
        {
            return counter.Decrement();
        }

        /// <summary>
        /// Atomically adds a signed amount to the counter.
        /// </summary>
        /// <param name="counter">The counter to update in place.</param>
        /// <param name="value">The amount to add.</param>
        /// <returns>This counter after the atomic operation.</returns>
        public static CounterInt64 operator +(CounterInt64 counter, long value)
        {
            return counter.Add(value);
        }

        /// <summary>
        /// Atomically subtracts a signed amount from the counter.
        /// </summary>
        /// <param name="counter">The counter to update in place.</param>
        /// <param name="value">The amount to subtract.</param>
        /// <returns>This counter after the atomic operation.</returns>
        public static CounterInt64 operator -(CounterInt64 counter, long value)
        {
            return counter.Subtract(value);
        }
    }
}
