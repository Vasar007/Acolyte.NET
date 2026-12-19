using System;
using System.Runtime.CompilerServices;

namespace Acolyte.Assertions
{
    public static partial class ThrowsExtensions
    {
        /// <summary>
        /// Checks if the <see cref="Guid" /> is empty.
        /// </summary>
        /// <param name="guid"><see cref="Guid" /> to check.</param>
        /// <param name="paramName">
        /// The name to report in the exception. If omitted, C# supplies the caller expression.
        /// </param>
        /// <returns>The original guid.</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="guid" /> presents empty guid.
        /// </exception>
        public static Guid ThrowIfEmpty(
            this Guid guid,
            [CallerArgumentExpression(nameof(guid))] string? paramName = null)
        {
            ArgumentOutOfRangeException.ThrowIfEqual(guid, Guid.Empty, paramName);
            return guid;
        }
    }
}
