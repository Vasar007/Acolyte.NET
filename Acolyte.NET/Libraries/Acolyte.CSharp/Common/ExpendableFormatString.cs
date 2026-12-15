using System.Collections.Generic;
using System.Linq;
using Acolyte.Assertions;

namespace Acolyte.Common
{
    /// <summary>
    /// Combines a composite format string with an initial sequence of arguments.
    /// </summary>
    public sealed class ExpendableFormatString
    {
        private readonly string _format;

        private readonly IEnumerable<object> _initialArgs;


        /// <summary>
        /// Stores the format and the arguments that precede any later arguments.
        /// </summary>
        /// <param name="format">The composite format string.</param>
        /// <param name="initialArgs">The sequence of initial arguments in placeholder order.</param>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="format" /> or <paramref name="initialArgs" /> is <see langword="null" />.
        /// </exception>
        public ExpendableFormatString(
            string format,
            IEnumerable<object> initialArgs)
        {
            _format = format.ThrowIfNull(nameof(format));
            _initialArgs = initialArgs.ThrowIfNull(nameof(initialArgs));
        }

        /// <summary>
        /// Stores the format and the arguments that precede any later arguments.
        /// </summary>
        /// <param name="format">The composite format string.</param>
        /// <param name="initialArgs">The array of initial arguments in placeholder order.</param>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="format" /> or <paramref name="initialArgs" /> is <see langword="null" />.
        /// </exception>
        public ExpendableFormatString(
            string format,
            params object[] initialArgs)
            : this(format, initialArgs.ThrowIfNull(nameof(initialArgs)).AsEnumerable())
        {
        }

        /// <summary>
        /// Formats the initial arguments followed by the additional arguments.
        /// </summary>
        /// <param name="additionalArgs">The sequence of arguments to append for this call.</param>
        /// <returns>The formatted text in the current culture.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="additionalArgs" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="System.FormatException">
        /// The format is invalid or refers to an argument outside the list.
        /// </exception>
        public string Format(IEnumerable<object> additionalArgs)
        {
            var args = _initialArgs.Concat(additionalArgs);
            return FormatInternal(args);
        }

        /// <summary>
        /// Formats the initial arguments followed by the additional arguments.
        /// </summary>
        /// <param name="additionalArgs">The array of arguments to append for this call.</param>
        /// <returns>The formatted text in the current culture.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="additionalArgs" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="System.FormatException">
        /// The format is invalid or refers to an argument outside the list.
        /// </exception>
        public string Format(params object[] additionalArgs)
        {
            return Format(additionalArgs.AsEnumerable());
        }

        private string FormatInternal(IEnumerable<object> args)
        {
            return string.Format(_format, args.ToArray());
        }
    }
}
