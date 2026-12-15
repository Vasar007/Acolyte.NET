using System;
using System.IO;
using System.IO.Compression;
using Acolyte.IO;
using Xunit;

namespace Acolyte.Tests.IO
{
    public sealed class StreamExtensionsTests : IDisposable
    {
        private const string OriginalContent = "Keep this content.";

        private readonly byte[] _source = { 1, 2, 3 };
        private readonly string _path;

        public StreamExtensionsTests()
        {
            _path = Path.GetTempFileName();
        }

        public void Dispose()
        {
            File.Delete(_path);
        }

        [Fact]
        public void SaveToFile_UnreadableStream_PreservesTheExistingFile()
        {
            // Arrange.
            File.WriteAllText(_path, OriginalContent);
            using var stream = new GZipStream(Stream.Null, CompressionMode.Compress);

            // Act.
            var save = () => stream.SaveToFile(_path, overwrite: true);

            // Assert.
            Assert.Throws<NotSupportedException>(save);
            Assert.Equal(OriginalContent, File.ReadAllText(_path));
        }

        [Fact]
        public void SaveToFile_WhenSeekThrows_ShouldPreserveTheExistingFile()
        {
            // Arrange.
            File.WriteAllText(_path, OriginalContent);
            using var stream = new FailingSeekStream();

            // Act.
            var save = () => stream.SaveToFile(_path, overwrite: true, seekToBegin: true);

            // Assert.
            Assert.Throws<IOException>(save);
            Assert.Equal(OriginalContent, File.ReadAllText(_path));
        }

        [Fact]
        public void SaveToFile_ForNonSeekableStream_ShouldLeaveThePathUnused()
        {
            // Arrange.
            File.Delete(_path);
            using var stream = new GZipStream(Stream.Null, CompressionMode.Decompress);

            // Act.
            var save = () => stream.SaveToFile(_path, overwrite: false, seekToBegin: true);

            // Assert.
            Assert.Throws<NotSupportedException>(save);
            Assert.False(File.Exists(_path));
        }

        [Fact]
        public void SaveToFile_ExistingFileWithoutOverwrite_RejectsTheWriteAndKeepsTheContent()
        {
            // Arrange.
            File.WriteAllText(_path, OriginalContent);
            const long initialPosition = 1;
            using var stream = new MemoryStream(_source, writable: false) { Position = initialPosition };

            // Act.
            var save = () => stream.SaveToFile(_path);

            // Assert.
            Assert.Throws<IOException>(save);
            Assert.Equal(OriginalContent, File.ReadAllText(_path));
            Assert.Equal(initialPosition, stream.Position);
        }

        [Fact]
        public void SaveToFile_WithSeekToBegin_ShouldCopyTheEntireStream()
        {
            // Arrange.
            File.WriteAllText(_path, OriginalContent);
            using var stream = new MemoryStream(_source, writable: false) { Position = 1 };

            // Act.
            stream.SaveToFile(_path, overwrite: true, seekToBegin: true);

            // Assert.
            Assert.Equal(_source, File.ReadAllBytes(_path));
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
