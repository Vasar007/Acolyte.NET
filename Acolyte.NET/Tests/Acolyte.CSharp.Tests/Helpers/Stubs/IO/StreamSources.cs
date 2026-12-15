using System.IO;
using System.IO.Compression;

namespace Acolyte.Tests.Helpers.Stubs.IO
{
    internal static class StreamSources
    {
        public static Stream Unreadable() => new GZipStream(Stream.Null, CompressionMode.Compress);

        public static Stream NonSeekable() => new GZipStream(Stream.Null, CompressionMode.Decompress);

        public static Stream WithFailingSeek() => new FailingSeekStream();

        public static MemoryStream ReadOnly(byte[] content, long position)
        {
            return new MemoryStream(content, writable: false) { Position = position };
        }

        private sealed class FailingSeekStream : MemoryStream
        {
            public override long Seek(long offset, SeekOrigin loc)
            {
                throw new IOException("Cannot rewind the stream.");
            }
        }
    }
}
