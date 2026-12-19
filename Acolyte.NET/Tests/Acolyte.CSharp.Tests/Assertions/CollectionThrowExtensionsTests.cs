using System;
using System.Collections.Generic;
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
        public void ThrowIfContainsNullValue_ForReferenceArray_ShouldReportTheFirstNull()
        {
            // Arrange.
            string?[] values = ["one", null, null];

            // Act.
            var error = Assert.Throws<ArgumentException>(nameof(values), () => values.ThrowIfContainsNullValue());

            // Assert.
            Assert.Contains("values[1]", error.Message);
        }

        [Fact]
        public void ThrowIfContainsNullValue_ForNullableElements_ShouldRejectMissingValues()
        {
            // Arrange.
            int?[] array = [1, null];
            var list = new List<int?>(array);
            var map = new Dictionary<int, int?> { [1] = 1, [2] = null };
            IReadOnlyDictionary<int, int?> view = map;

            // Act & Assert.
            Assert.Throws<ArgumentException>(nameof(array), () => array.ThrowIfContainsNullValue());
            Assert.Throws<ArgumentException>(nameof(list), () => list.ThrowIfContainsNullValue());
            Assert.Throws<ArgumentException>(nameof(map), () => map.ThrowIfContainsNullValue());
            Assert.Throws<ArgumentException>(nameof(map), () => map.ThrowIfContainsNullValue(false));
            Assert.Throws<ArgumentException>(nameof(view), () => view.ThrowIfContainsNullValue(false));
        }

        [Fact]
        public void ThrowIfContainsNullValue_ForDerivedList_ShouldUseItsEnumerator()
        {
            // Arrange.
            List<int> values = new ListWithNull();

            // Act & Assert.
            Assert.Throws<ArgumentException>(nameof(values), () => values.ThrowIfContainsNullValue());
        }

        [Fact]
        public void ThrowIfNullOrEmpty_ForIterator_ShouldDisposeAfterTheFirstItem()
        {
            // Arrange.
            var items = new IteratorProbe("first");

            // Act.
            var result = items.ThrowIfNullOrEmpty();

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
            var result = items.ThrowIfNullOrEmpty();

            // Assert.
            Assert.Same(items, result);
        }

        [Fact]
        public void ThrowIfNullOrEmpty_ForEmptyCollection_ShouldRejectItWithoutEnumeration()
        {
            // Arrange.
            var items = new CountOnlyCollection();

            // Act & Assert.
            Assert.Throws<ArgumentException>(nameof(items), () => items.ThrowIfNullOrEmpty());
        }

        [Fact]
        public void ThrowIfContainsNullValue_ForIterator_ShouldReportFirstNullAndDispose()
        {
            // Arrange.
            var items = new IteratorProbe("first", null);

            // Act.
            var validate = () => items.ThrowIfContainsNullValue();

            // Assert.
            var error = Assert.Throws<ArgumentException>(nameof(items), validate);
            Assert.Contains($"{nameof(items)}[1]", error.Message);
            Assert.Equal(1, items.EnumeratorCount);
            Assert.True(items.WasDisposed);
        }

        [Fact]
        public void CollectionGuards_WithOmittedName_ShouldReportTheInput()
        {
            // Arrange.
            string?[] entries = [null];
            var numbers = new ArraySegment<int>([1]);

            // Act & Assert.
            Assert.Throws<ArgumentException>(nameof(entries), () => entries.ThrowIfContainsNull());
            Assert.Throws<ArgumentException>(nameof(numbers), () => numbers.ThrowIfContainsNullValue(true));
            Assert.Throws<ArgumentException>(nameof(numbers), () => numbers.ThrowIfNullOrEmpty(true));
        }

        [Fact]
        public void DictionaryGuards_ForNullValue_ShouldReportTheDictionary()
        {
            // Arrange.
            IReadOnlyDictionary<int, string?> names = new Dictionary<int, string?> { [1] = null };

            // Act & Assert.
            Assert.Throws<ArgumentException>(nameof(names), () => names.ThrowIfContainsNull());
            Assert.Throws<ArgumentException>(nameof(names), () => names.ThrowIfContainsNullValue());
            Assert.Throws<ArgumentException>(nameof(names), () => names.ThrowIfContainsNullValue(true));
        }

        [Fact]
        public void ThrowIfContainsNullValue_ForNullDictionary_ShouldKeepTheCallerName()
        {
            // Arrange.
            IReadOnlyDictionary<int, string?>? names = null;
            const string label = "aliases";

            // Act & Assert.
            Assert.Throws<ArgumentNullException>(nameof(names), () => names.ThrowIfContainsNullValue());
            Assert.Throws<ArgumentNullException>(label, () => names.ThrowIfContainsNullValue(label));
        }
    }
}
