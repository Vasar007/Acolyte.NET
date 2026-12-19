using System;
using System.Collections.Generic;
using System.Linq;
using Acolyte.Assertions;

namespace Acolyte.Common
{
    /// <summary>
    /// Formats text on first use and caches it for later calls.
    /// Concurrent access during the first use requires external synchronization.
    /// </summary>
    public sealed class FormatString : IEquatable<FormatString>
    {
        private readonly Lazy<string> _lazyValue;

        /// <summary>
        /// Gets the formatted text. The first access uses the current culture.
        /// </summary>
        /// <exception cref="System.FormatException">
        /// The format is invalid or refers to an argument outside the list.
        /// </exception>
        public string Value => _lazyValue.Value;


        /// <summary>
        /// Stores the format and its arguments for use on the first read.
        /// </summary>
        /// <param name="format">The composite format string.</param>
        /// <param name="args">The sequence of arguments in placeholder order.</param>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="format" /> or <paramref name="args" /> is <see langword="null" />.
        /// </exception>
        public FormatString(
            string format,
            IEnumerable<object> args)
        {
            ArgumentNullException.ThrowIfNull(format);
            ArgumentNullException.ThrowIfNull(args);

            _lazyValue = new Lazy<string>(() => FormatInternal(format, args), isThreadSafe: false);
        }

        /// <summary>
        /// Stores the format and its arguments for use on the first read.
        /// </summary>
        /// <param name="format">The composite format string.</param>
        /// <param name="args">The array of arguments in placeholder order.</param>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="format" /> or <paramref name="args" /> is <see langword="null" />.
        /// </exception>
        public FormatString(
            string format,
            params object[] args)
            : this(format, args.ThrowIfNull().AsEnumerable())
        {
        }

        #region Object Overridden Methods

        /// <inheritdoc />
        public override string ToString()
        {
            return Value;
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            return System.HashCode.Combine(Value);
        }

        /// <inheritdoc />
        public override bool Equals(object? obj)
        {
            return Equals(obj as FormatString);
        }

        #endregion

        #region IEquatable<FormatString> Implementation

        /// <inheritdoc />
        public bool Equals(FormatString? other)
        {
            if (other is null) return false;

            if (ReferenceEquals(this, other)) return true;

            return Value.Equals(other.Value);
        }

        #endregion

        /// <summary>
        /// Determines whether two specified instances of <see cref="FormatString" /> are equal.
        /// </summary>
        /// <param name="left">Left hand side object to compare.</param>
        /// <param name="right">Right hand side object to compare.</param>
        /// <returns>
        /// <see langword="true" /> if values are memberwise equals; otherwise,
        /// <see langword="false" />.
        /// </returns>
        public static bool operator ==(FormatString? left, FormatString? right)
        {
            return Equals(left, right);
        }

        /// <summary>
        /// Determines whether two specified instances of <see cref="FormatString" /> are not equal.
        /// </summary>
        /// <param name="left">Left hand side object to compare.</param>
        /// <param name="right">Right hand side object to compare.</param>
        /// <returns>
        /// <see langword="true" /> if values are not memberwise equals; otherwise,
        /// <see langword="false" />.
        /// </returns>
        public static bool operator !=(FormatString? left, FormatString? right)
        {
            return !(left == right);
        }

        private static string FormatInternal(string format, IEnumerable<object> args)
        {
            return string.Format(format, args.ToArray());
        }
    }
}
