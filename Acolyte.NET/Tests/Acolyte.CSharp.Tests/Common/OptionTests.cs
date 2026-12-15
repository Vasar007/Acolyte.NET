using System;
using System.Collections.Generic;
using Acolyte.Common;
using Xunit;

namespace Acolyte.Tests.Common
{
    public sealed class OptionTests
    {
        public OptionTests()
        {
        }

        [Fact]
        public void Some_ForZero_ShouldPreserveAndMapTheValue()
        {
            // Arrange.
            const int value = 0;
            const int expected = 1;

            // Act.
            var option = Option.Some(value);
            var mapped = option.Select(item => item + 1);

            // Assert.
            Assert.True(option.HasValue);
            Assert.Equal(value, option.Value);
            Assert.Equal(expected, mapped.Value);
            Assert.Equal(Option.Some(expected), mapped);
            Assert.NotEqual(option, mapped);
            Assert.NotEqual(default, option);
        }

        [Fact]
        public void Select_ForNull_ShouldSkipTheMap()
        {
            // Arrange.
            var option = new Option<string>(null);

            // Act.
            var mapped = option.Select<int>(_ => throw new InvalidOperationException("Unexpected map."));

            // Assert.
            Assert.False(option.HasValue);
            Assert.False(mapped.HasValue);
            Assert.Throws<InvalidOperationException>(() => option.Value);
        }

        [Fact]
        public void Equals_ForAbsentIntegers_ShouldFindTheDefaultInASet()
        {
            // Arrange.
            Option<int> none = Option.None;
            Option<int> absent = default;
            var options = new HashSet<Option<int>> { none };

            // Act & Assert.
            Assert.Equal(absent, none);
            Assert.Contains(absent, options);
        }
    }
}
