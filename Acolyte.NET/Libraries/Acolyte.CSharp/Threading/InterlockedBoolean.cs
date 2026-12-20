using System.Threading;

namespace Acolyte.Threading
{
    /// <summary>
    /// Holds a Boolean flag that callers can share and change atomically.
    /// </summary>
    public sealed class InterlockedBoolean
    {
        private bool _value;

        /// <summary>
        /// Creates a flag set to <see langword="false" />.
        /// </summary>
        public InterlockedBoolean()
        {
        }

        /// <summary>
        /// Creates a flag with the specified initial value.
        /// </summary>
        /// <param name="value">The initial value.</param>
        public InterlockedBoolean(bool value)
        {
            _value = value;
        }

        /// <summary>
        /// Reads a snapshot or sets the current value. Use <see cref="TrySet(bool)" /> to detect a change.
        /// </summary>
        public bool Value
        {
            get => Volatile.Read(ref _value);
            set => Exchange(value);
        }

        /// <summary>
        /// Atomically replaces the flag and returns its previous value.
        /// </summary>
        /// <param name="value">The new value.</param>
        /// <returns>The value immediately before this call wrote the flag.</returns>
        public bool Exchange(bool value) => Interlocked.Exchange(ref _value, value);

        /// <summary>
        /// Atomically sets this flag and reports whether it changed.
        /// </summary>
        /// <param name="value">The desired state.</param>
        /// <returns>True only for a call that changed the value.</returns>
        public bool TrySet(bool value) => TrySet(ref _value, value);

        /// <summary>
        /// Atomically sets a flag and reports whether this call changed it.
        /// </summary>
        /// <param name="location">The flag to update.</param>
        /// <param name="value">The desired state.</param>
        /// <returns>
        /// <see langword="true" /> if this call changed the flag.
        /// <see langword="false" /> if the flag already held the requested value.
        /// </returns>
        /// <remarks>
        /// Use <see cref="Interlocked.Exchange{T}(ref T, T)" /> to get the previous value.
        /// </remarks>
        public static bool TrySet(ref bool location, bool value)
        {
            return Interlocked.Exchange(ref location, value) != value;
        }
    }
}
