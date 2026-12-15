using System.Globalization;
using Acolyte.Assertions;

namespace Acolyte.Common
{
    /// <summary>
    /// Builds names from prefixes and hash codes.
    /// </summary>
    public static class NameGenerator
    {
        /// <summary>
        /// Appends an object hash code to a prefix.
        /// </summary>
        /// <remarks>
        /// Distinct objects can have the same hash code and produce the same name.
        /// </remarks>
        /// <param name="prefix">The name prefix, or <see langword="null" /> for no prefix.</param>
        /// <param name="obj">The object that supplies the hash code.</param>
        /// <returns>The prefix followed by the hash code in invariant decimal form.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="obj" /> is <see langword="null" />.
        /// </exception>
        public static string MakeUniqueFromHash(string? prefix, object obj)
        {
            obj.ThrowIfNull(nameof(obj));

            int hashCode = obj.GetHashCode();
            string hashCodeAsString = hashCode.ToString(
                NumberFormatInfo.InvariantInfo
            );

            return $"{prefix}{hashCodeAsString}";
        }
    }
}
