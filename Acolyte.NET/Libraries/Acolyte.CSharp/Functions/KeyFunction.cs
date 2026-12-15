using System;

namespace Acolyte.Functions
{
    /// <summary>
    /// Provides key selectors that ignore the contents of the element.
    /// </summary>
    /// <typeparam name="TElement">The input type of the selector.</typeparam>
    public static class KeyFunction<TElement>
    {
        // Keep parameter to allow use this function directly in LINQ methods.
        /// <summary>
        /// Gets a selector that creates a new GUID on each call.
        /// </summary>
        public static Func<TElement, Guid> Simple { get; } = _ => Guid.NewGuid();
    }
}
