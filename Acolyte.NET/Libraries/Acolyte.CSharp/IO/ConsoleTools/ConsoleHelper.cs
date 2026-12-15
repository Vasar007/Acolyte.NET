using System;
using System.Text;

namespace Acolyte.IO.ConsoleTools
{
    /// <summary>
    /// Sets console input and output options.
    /// </summary>
    public static class ConsoleHelper
    {
        /// <summary>
        /// Sets both console encodings to little-endian UTF-16.
        /// </summary>
        public static void SetupUnicodeEncoding()
        {
            // Setup encoding.
            Console.InputEncoding = Encoding.Unicode;
            Console.OutputEncoding = Encoding.Unicode;
        }
    }
}
