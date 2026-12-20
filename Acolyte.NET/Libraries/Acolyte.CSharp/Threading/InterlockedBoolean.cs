using System.Threading;

namespace Acolyte.Threading
{
    /// <summary>
    /// Reports whether an atomic write changed a Boolean value.
    /// </summary>
    public static class InterlockedBoolean
    {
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
