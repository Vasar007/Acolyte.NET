using System;
using System.Runtime.CompilerServices;
using Acolyte.Common;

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
        /// <exception cref="ArgumentNullException">
        /// <paramref name="paramName" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// <paramref name="guid" /> presents empty guid.
        /// </exception>
        public static Guid ThrowIfEmpty(
            this Guid guid,
            [CallerArgumentExpression(nameof(guid))] string paramName = "")
        {
            paramName.ThrowIfNull();

            if (guid.IsEmpty())
            {
                throw new ArgumentException($"{paramName} is empty.", paramName);
            }

            return guid;
        }
    }
}
