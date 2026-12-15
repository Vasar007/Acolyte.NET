using System;
using System.IO;
using Acolyte.Assertions;

namespace Acolyte.IO
{
    /// <summary>
    /// Contains extension methods to work with streams.
    /// </summary>
    public static class StreamExtensions
    {
        public static void SaveToFile(this Stream stream, string path)
        {
            SaveToFile(stream, path, overwrite: false);
        }

        public static void SaveToFile(this Stream stream, string path, bool overwrite)
        {
            SaveToFile(stream, path, overwrite, seekToBegin: false);
        }

        public static void SaveToFile(this Stream stream, string path, bool overwrite,
            bool seekToBegin)
        {
            stream.ThrowIfNull(nameof(stream));

            if (!stream.CanRead)
            {
                if (!stream.CanWrite && !stream.CanSeek) throw new ObjectDisposedException(nameof(stream));
                throw new NotSupportedException("The source stream does not support reading.");
            }

            if (seekToBegin)
            {
                if (!stream.CanSeek)
                {
                    throw new NotSupportedException(
                        "Provided stream does not support seeking operation."
                    );
                }
                stream.Seek(0, SeekOrigin.Begin);
            }

            FileMode mode = overwrite ? FileMode.Create : FileMode.CreateNew;
            using var destination = new FileStream(path, mode, FileAccess.Write);
            stream.CopyTo(destination);
        }
    }
}
