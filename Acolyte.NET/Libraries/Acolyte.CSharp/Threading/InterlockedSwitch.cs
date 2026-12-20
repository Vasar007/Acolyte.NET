using System.Threading;

namespace Acolyte.Threading
{
    /// <summary>
    /// Lets one caller acquire a switch until a caller releases it.
    /// </summary>
    /// <remarks>
    /// The switch starts free. A second attempt to acquire it fails, even on the same thread.
    /// Any caller can release it. The switch does not track the owner.
    /// </remarks>
    public sealed class InterlockedSwitch
    {
        private bool _acquired;

        /// <summary>
        /// Gets a snapshot of the switch state. Use <see cref="TryAcquire" /> to claim the switch.
        /// </summary>
        public bool IsAcquired => Volatile.Read(ref _acquired);

        /// <summary>
        /// Attempts to acquire the switch without waiting.
        /// </summary>
        /// <returns><see langword="true" /> only for the caller that changed the state from free to acquired.</returns>
        public bool TryAcquire() => InterlockedBoolean.TrySet(ref _acquired, true);

        /// <summary>
        /// Releases the switch so another caller can acquire it.
        /// </summary>
        /// <returns><see langword="true" /> only for the caller that changed the state from acquired to free.</returns>
        public bool TryRelease() => InterlockedBoolean.TrySet(ref _acquired, false);
    }
}
