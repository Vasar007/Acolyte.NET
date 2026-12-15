using System;
using System.IO;
using Acolyte.IO;
using Acolyte.Tests.Helpers.IO;
using Acolyte.Tests.Helpers.Stubs.IO;
using Xunit;

namespace Acolyte.Tests.IO
{
    public sealed class StreamExtensionsTests
    {
        private const string OriginalContent = "Keep this content.";

        private readonly byte[] _source = { 1, 2, 3 };

        public StreamExtensionsTests()
        {
        }

        [Fact]
        public void SaveToFile_UnreadableStream_PreservesTheExistingFile()
        {
            // Arrange.
            using var destination = TemporaryDestination.WithContent(OriginalContent);
            using var stream = StreamSources.Unreadable();

            // Act.
            var save = () => stream.SaveToFile(destination.Path, overwrite: true);

            // Assert.
            Assert.Throws<NotSupportedException>(save);
            Assert.Equal(OriginalContent, File.ReadAllText(destination.Path));
        }

        [Fact]
        public void SaveToFile_WhenSeekThrows_ShouldPreserveTheExistingFile()
        {
            // Arrange.
            using var destination = TemporaryDestination.WithContent(OriginalContent);
            using var stream = StreamSources.WithFailingSeek();

            // Act.
            var save = () => stream.SaveToFile(destination.Path, overwrite: true, seekToBegin: true);

            // Assert.
            Assert.Throws<IOException>(save);
            Assert.Equal(OriginalContent, File.ReadAllText(destination.Path));
        }

        [Fact]
        public void SaveToFile_ForNonSeekableStream_ShouldLeaveThePathUnused()
        {
            // Arrange.
            using var destination = TemporaryDestination.Missing();
            using var stream = StreamSources.NonSeekable();

            // Act.
            var save = () => stream.SaveToFile(destination.Path, overwrite: false, seekToBegin: true);

            // Assert.
            Assert.Throws<NotSupportedException>(save);
            Assert.False(File.Exists(destination.Path));
        }

        [Fact]
        public void SaveToFile_ExistingFileWithoutOverwrite_RejectsTheWriteAndKeepsTheContent()
        {
            // Arrange.
            using var destination = TemporaryDestination.WithContent(OriginalContent);
            const long initialPosition = 1;
            using var stream = StreamSources.ReadOnly(_source, position: initialPosition);

            // Act.
            var save = () => stream.SaveToFile(destination.Path);

            // Assert.
            Assert.Throws<IOException>(save);
            Assert.Equal(OriginalContent, File.ReadAllText(destination.Path));
            Assert.Equal(initialPosition, stream.Position);
        }

        [Fact]
        public void SaveToFile_WithSeekToBegin_ShouldCopyTheEntireStream()
        {
            // Arrange.
            using var destination = TemporaryDestination.WithContent(OriginalContent);
            using var stream = StreamSources.ReadOnly(_source, position: 1);

            // Act.
            stream.SaveToFile(destination.Path, overwrite: true, seekToBegin: true);

            // Assert.
            Assert.Equal(_source, File.ReadAllBytes(destination.Path));
        }
    }
}
