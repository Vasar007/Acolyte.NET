using System;
using Acolyte.Assertions;
using Acolyte.Basic.Disposal;

namespace Acolyte.IO.ConsoleTools
{
    /// <summary>
    /// Sets a console foreground color for the lifetime of the scope.
    /// </summary>
    public sealed class ConsoleColorScope : Disposable
    {
        private readonly ConsoleColor _resetColor;

        /// <summary>
        /// Changes the foreground color and stores the color to use on disposal.
        /// </summary>
        /// <param name="consoleColor">The foreground color for this scope.</param>
        /// <param name="resetColor">The color to set on disposal. The default is white.</param>
        /// <exception cref="System.ArgumentOutOfRangeException">Either color is undefined.</exception>
        public ConsoleColorScope(
            ConsoleColor consoleColor,
            ConsoleColor resetColor = ConsoleColor.White)
        {
            consoleColor.ThrowIfUndefined(nameof(consoleColor));

            _resetColor = resetColor.ThrowIfUndefined(nameof(resetColor));
            Console.ForegroundColor = consoleColor;
        }

        #region IDisposable Implementation

        /// <summary>
        /// Sets the console foreground to the reset color.
        /// </summary>
        protected override void DisposeInternal()
        {
            Console.ForegroundColor = _resetColor;
        }

        #endregion
    }
}
