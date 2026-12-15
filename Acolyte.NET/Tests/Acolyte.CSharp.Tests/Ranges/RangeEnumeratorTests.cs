using System;
using System.Collections.Generic;
using System.Linq;
using Acolyte.Ranges;
using Xunit;

namespace Acolyte.Tests.Ranges
{
    public sealed class RangeEnumeratorTests
    {
        public RangeEnumeratorTests()
        {
        }

        [Fact]
        public void MoveNext_ForEmptyLoop_ShouldStopAfterOneRestart()
        {
            // Arrange.
            int attempts = 0;
            using var enumerator = LoopedEnumerable.From(EmptySource()).GetEnumerator();

            // Act.
            bool found = enumerator.MoveNext();

            // Assert.
            Assert.False(found);
            Assert.Equal(2, attempts);

            IEnumerable<int> EmptySource()
            {
                if (++attempts > 2) throw new InvalidOperationException("Unexpected second restart.");
                yield break;
            }
        }

        [Fact]
        public void MoveNext_ForFiniteRange_ShouldStopAfterOnePass()
        {
            // Arrange.
            var source = new[] { 1, 2 };

            // Act.
            var result = RangeEnumerable.From(source, isInfinite: false).Take(source.Length + 1);

            // Assert.
            Assert.Equal(source, result);
        }

        [Fact]
        public void MoveNext_ForNonEmptyLoop_ShouldRepeatTheSource()
        {
            // Arrange.
            var source = new[] { 4, 7 };
            var expected = new[] { source[0], source[1], source[0], source[1], source[0] };

            // Act.
            var result = LoopedEnumerable.From(source).Take(expected.Length);

            // Assert.
            Assert.Equal(expected, result);
        }
    }
}
