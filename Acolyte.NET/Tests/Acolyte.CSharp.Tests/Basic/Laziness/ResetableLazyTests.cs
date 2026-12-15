using System;
using System.Threading;
using Acolyte.Basic.Laziness;
using Xunit;

namespace Acolyte.Tests.Basic.Laziness
{
    public sealed class ResetableLazyTests
    {
        public ResetableLazyTests()
        {
        }

        [Fact]
        public void Reset_DisposesOnlyTheCreatedValueAndReturnsToTheFactory()
        {
            int calls = 0;
            int? validated = null;
            int? disposed = null;
            var lazy = new ResetableLazy<int>(
                () => ++calls,
                LazyThreadSafetyMode.ExecutionAndPublication,
                value => validated = value,
                value => disposed = value
            );

            lazy.Reset();
            Assert.Null(disposed);
            Assert.Equal(0, calls);
            lazy.Value = 42;
            Assert.Equal(42, validated);
            Assert.Equal(42, lazy.Value);
            lazy.Reset();

            Assert.Equal(42, disposed);
            Assert.False(lazy.IsValueCreated);
            Assert.Equal(1, lazy.Value);
            Assert.Equal(1, lazy.Value);
            Assert.Equal(1, calls);
        }

        [Fact]
        public void Reset_DisposesTheOriginalStreamWithDefaultSettings()
        {
            var lazy = new ResetableLazy<System.IO.MemoryStream>(() => new System.IO.MemoryStream());
            using var stream = lazy.Value;
            Assert.True(stream.CanRead);

            lazy.Reset();

            Assert.False(stream.CanRead);
            Assert.False(lazy.IsValueCreated);
        }

        [Fact]
        public void Value_RejectsAnInvalidReplacementBeforeChangingTheValue()
        {
            var lazy = new ResetableLazy<int>(
                () => 1,
                LazyThreadSafetyMode.None,
                value => throw new ArgumentOutOfRangeException(nameof(value))
            );

            Assert.Throws<ArgumentOutOfRangeException>("value", () => lazy.Value = 2);
            Assert.Equal(1, lazy.Value);
        }

        [Fact]
        public void Constructor_IdentifiesTheMissingDisposalAction()
        {
            Assert.Throws<ArgumentNullException>(
                "disposeAction",
                () => new ResetableLazy<int>(() => 1, LazyThreadSafetyMode.None, null, null!)
            );
        }

        [Fact]
        public void PublicationOnly_RetriesAfterFactoryFailureOnEachReset()
        {
            int calls = 0;
            var lazy = new ResetableLazy<int>(
                () => ++calls % 2 == 0 ? calls : throw new InvalidOperationException(),
                LazyThreadSafetyMode.PublicationOnly
            );

            Assert.Throws<InvalidOperationException>(() => lazy.Value);
            Assert.Equal(2, lazy.Value);
            lazy.Reset();
            Assert.Throws<InvalidOperationException>(() => lazy.Value);
            Assert.Equal(4, lazy.Value);
        }

        [Fact]
        public void Constructor_IdentifiesTheMissingFactory()
        {
            Assert.Throws<ArgumentNullException>("valueFactory", () => new ResetableLazy<int>(null!));
        }
    }
}
