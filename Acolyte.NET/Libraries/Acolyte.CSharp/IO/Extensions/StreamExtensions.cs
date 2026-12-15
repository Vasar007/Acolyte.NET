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
        /// <summary>
        /// Copies the unread part of a stream to a new file.
        /// </summary>
        /// <param name="stream">The source stream. The caller retains ownership.</param>
        /// <param name="path">The path of the new file.</param>
        /// <exception cref="IOException">A file already exists at the destination.</exception>
        public static void SaveToFile(this Stream stream, string path)
        {
            SaveToFile(stream, path, overwrite: false);
        }

        /// <summary>
        /// Copies from the current stream position to the end of the stream.
        /// </summary>
        /// <param name="stream">The source stream. The caller retains ownership.</param>
        /// <param name="path">The destination file path.</param>
        /// <param name="overwrite">Set to <see langword="true" /> to replace an existing file.</param>
        /// <exception cref="IOException">The destination exists and overwrite is disabled.</exception>
        public static void SaveToFile(this Stream stream, string path, bool overwrite)
        {
            SaveToFile(stream, path, overwrite, seekToBegin: false);
        }

        /// <summary>
        /// Copies a stream to a file, optionally from the beginning.
        /// </summary>
        /// <remarks>
        /// The method checks readability and performs any requested seek before it opens the file.
        /// A copy failure after that point can leave an incomplete file. The source position is not restored.
        /// </remarks>
        /// <param name="stream">The source stream. The caller retains ownership.</param>
        /// <param name="path">The destination file path.</param>
        /// <param name="overwrite">Set to <see langword="true" /> to replace an existing file.</param>
        /// <param name="seekToBegin">Set to <see langword="true" /> to rewind the stream first.</param>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="stream" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="NotSupportedException">
        /// The stream does not support reading or the requested seek.
        /// </exception>
        /// <exception cref="ObjectDisposedException">
        /// The stream supports none of the read, write or seek operations.
        /// </exception>
        /// <exception cref="IOException">
        /// The destination exists and overwrite is disabled, or an I/O operation fails.
        /// </exception>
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
