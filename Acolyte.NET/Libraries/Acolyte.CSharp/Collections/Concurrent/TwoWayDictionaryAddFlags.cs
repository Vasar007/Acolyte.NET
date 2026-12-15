using System;

namespace Acolyte.Collections.Concurrent
{
    /// <summary>
    /// Controls factory execution and conflict handling for a two-way dictionary.
    /// </summary>
    [Flags]
    public enum TwoWayDictionaryAddFlags
    {
        /// <summary>
        /// Run the factory outside the write lock and throw if another pair already uses its result.
        /// </summary>
        None = 0,
        /// <summary>
        /// On a conflict, trace a warning and return the factory result without adding the pair.
        /// </summary>
        Safe = 1,
        /// <summary>
        /// Run the factory under the write lock. This option permits disposable results.
        /// </summary>
        Blocking = 2,
        /// <summary>
        /// Run the factory under the write lock and use <see cref="Safe" /> to handle conflicts.
        /// </summary>
        BlockingSafe = Blocking | Safe
    }
}
