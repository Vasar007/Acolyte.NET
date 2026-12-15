using System;
using System.Collections;
using System.Collections.Generic;
using Acolyte.Assertions;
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
            bool disposed = false;
            var items = ReadItems(() => disposed = true);

            // Act.
            var result = items.ThrowIfNullOrEmpty(nameof(items));

            // Assert.
            Assert.Same(items, result);
            Assert.True(disposed);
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
            bool disposed = false;
            var items = ReadItems(() => disposed = true);

            // Act.
            var validate = () => items.ThrowIfContainsNullValue(nameof(items));

            // Assert.
            var error = Assert.Throws<ArgumentException>(nameof(items), validate);
            Assert.Contains($"{nameof(items)}[1]", error.Message);
            Assert.True(disposed);
        }

        #region Helper Methods

        private static IEnumerable<string?> ReadItems(Action onDispose)
        {
            try
            {
                yield return "first";
                yield return null;
                throw new InvalidOperationException("The scan continued past the first null.");
            }
            finally
            {
                onDispose();
            }
        }

        #endregion

        private sealed class CountOnlyCollection : ArrayList
        {
            public override IEnumerator GetEnumerator()
            {
                throw new InvalidOperationException("Use the collection count.");
            }
        }
    }
}
