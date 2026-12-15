using System;
using System.IO;
using System.IO.Compression;
using Acolyte.IO;
using Xunit;

namespace Acolyte.Tests.IO
{
    public sealed class StreamExtensionsTests
    {
        public StreamExtensionsTests()
        {
        }

        [Fact]
        public void SaveToFile_UnreadableStream_PreservesTheExistingFile()
        {
            // Arrange.
            const string original = "Keep this content.";
            string path = Path.GetTempFileName();
            try
            {
                File.WriteAllText(path, original);
                using var stream = new GZipStream(Stream.Null, CompressionMode.Compress);

                // Act.
                var save = () => stream.SaveToFile(path, overwrite: true);

                // Assert.
                Assert.Throws<NotSupportedException>(save);
                Assert.Equal(original, File.ReadAllText(path));
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void SaveToFile_WhenSeekThrows_ShouldPreserveTheExistingFile()
        {
            // Arrange.
            const string original = "Keep this content.";
            string path = Path.GetTempFileName();
            try
            {
                File.WriteAllText(path, original);
                using var stream = new FailingSeekStream();

                // Act.
                var save = () => stream.SaveToFile(path, overwrite: true, seekToBegin: true);

                // Assert.
                Assert.Throws<IOException>(save);
                Assert.Equal(original, File.ReadAllText(path));
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void SaveToFile_ForNonSeekableStream_ShouldLeaveThePathUnused()
        {
            // Arrange.
            string path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            using var stream = new GZipStream(Stream.Null, CompressionMode.Decompress);
            try
            {
                // Act.
                var save = () => stream.SaveToFile(path, overwrite: false, seekToBegin: true);

                // Assert.
                Assert.Throws<NotSupportedException>(save);
                Assert.False(File.Exists(path));
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void SaveToFile_WithSeekToBegin_ShouldCopyTheEntireStream()
        {
            // Arrange.
            var content = new byte[] { 1, 2, 3 };
            using var stream = new MemoryStream(content) { Position = 1 };
            string path = Path.GetTempFileName();
            try
            {
                // Act.
                stream.SaveToFile(path, overwrite: true, seekToBegin: true);

                // Assert.
                Assert.Equal(content, File.ReadAllBytes(path));
            }
            finally
            {
                File.Delete(path);
            }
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
