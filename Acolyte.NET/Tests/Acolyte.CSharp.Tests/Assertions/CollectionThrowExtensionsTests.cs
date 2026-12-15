using System;
using Acolyte.Assertions;
using Acolyte.Tests.Helpers.Stubs.Collections;
using Xunit;

namespace Acolyte.Tests.Assertions
{
    public sealed class CollectionThrowExtensionsTests
    {
        public CollectionThrowExtensionsTests()
        {
        }

        [Fact]
        public void ThrowIfNullOrEmpty_ForIterator_ShouldDisposeAfterTheFirstItem()
        {
            // Arrange.
            var items = new IteratorProbe("first");

            // Act.
            var result = items.ThrowIfNullOrEmpty(nameof(items));

            // Assert.
            Assert.Same(items, result);
            Assert.Equal(1, items.EnumeratorCount);
            Assert.True(items.WasDisposed);
        }

        [Fact]
        public void ThrowIfNullOrEmpty_ForCollection_ShouldUseCountWithoutEnumeration()
        {
            // Arrange.
            var items = new CountOnlyCollection { "item" };

            // Act.
            var result = items.ThrowIfNullOrEmpty(nameof(items));

            // Assert.
            Assert.Same(items, result);
        }

        [Fact]
        public void ThrowIfNullOrEmpty_ForEmptyCollection_ShouldRejectItWithoutEnumeration()
        {
            // Arrange.
            var items = new CountOnlyCollection();

            // Act & Assert.
            Assert.Throws<ArgumentException>(nameof(items), () => items.ThrowIfNullOrEmpty(nameof(items)));
        }

        [Fact]
        public void ThrowIfContainsNullValue_ForIterator_ShouldReportFirstNullAndDispose()
        {
            // Arrange.
            var items = new IteratorProbe("first", null);

            // Act.
            var validate = () => items.ThrowIfContainsNullValue(nameof(items));

            // Assert.
            var error = Assert.Throws<ArgumentException>(nameof(items), validate);
            Assert.Contains($"{nameof(items)}[1]", error.Message);
            Assert.Equal(1, items.EnumeratorCount);
            Assert.True(items.WasDisposed);
        }
    }
}
