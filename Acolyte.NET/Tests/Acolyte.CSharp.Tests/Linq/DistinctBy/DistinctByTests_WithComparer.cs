using System;
using System.Collections.Generic;
using Acolyte.Functions;
using Acolyte.Linq;
using Acolyte.Tests.Cases.Parameterized;
using Acolyte.Tests.Collections;
using Acolyte.Tests.Mocked;
using Xunit;
using Enumerable = System.Linq.Enumerable;

namespace Acolyte.Tests.Linq.DistinctBy
{
    public sealed partial class DistinctByTests
    {
        #region Null Values

        [Fact]
        public void DistinctBy_WithComparer_ForNullValue_ShouldFail()
        {
            // Arrange.
            const IEnumerable<int>? nullValue = null;
            Func<int, bool> discardKeySelector = DiscardFunction<int, bool>.Instance;
            var keyComparer = MockEqualityComparer<bool>.Default;

            // Act & Assert.
            Assert.Throws<ArgumentNullException>(
                "source",
                () => nullValue!.DistinctBy(discardKeySelector, keyComparer)
            );
            keyComparer.VerifyNoCalls();
        }

        [Fact]
        public void DistinctBy_WithComparer_ForNullKeySelector_ShouldFail()
        {
            // Arrange.
            IEnumerable<int> emptyCollection = EnumerableHelper.Empty<int>();
            const Func<int, bool>? keySelector = null;
            var keyComparer = MockEqualityComparer<bool>.Default;

            // Act & Assert.
            Assert.Throws<ArgumentNullException>(
                "keySelector",
                () => emptyCollection.DistinctBy(keySelector!, keyComparer)
            );
            keyComparer.VerifyNoCalls();
        }

        [Fact]
        public void DistinctBy_WithComparer_ForNullComparer_ShouldUseDefaultComparer()
        {
            // Arrange.
            var source = new[] { 5, 3, 8, 2 };
            var expected = new[] { source[0], source[2] };

            // Act.
            var actualResult = source.DistinctBy(NumberParityFunction.IsEven, keyComparer: null);

            // Assert.
            Assert.NotNull(actualResult);
            Assert.Equal(expected, actualResult);
        }

        #endregion

        #region Empty Values

        [Fact]
        public void DistinctBy_WithComparer_ForEmptyCollection_ShouldDoNothing()
        {
            // Arrange.
            IEnumerable<int> emptyCollection = EnumerableHelper.Empty<int>();
            Func<int, bool> keySelector = item => NumberParityFunction.IsEven(item);
            var keyComparer = MockEqualityComparer<bool>.Default;

            // Act.
            var actualResult = emptyCollection.DistinctBy(keySelector, keyComparer);

            // Assert.
            Assert.Equal(emptyCollection, actualResult);
            keyComparer.VerifyNoCalls();
        }

        #endregion

        #region First Item Per Key

        [Fact]
        public void DistinctBy_WithComparer_UniqueKeys_PreservesSourceOrder()
        {
            // Arrange.
            var source = new[] { 3, 1, 2 };
            var comparer = CreateKeyComparer();

            // Act.
            var actual = source.DistinctBy(GetKey, comparer);

            // Assert.
            Assert.Equal(source, actual);
            comparer.VerifyGetHashCodeCallsOnceForEach(source);
        }

        [Theory]
        [ClassData(typeof(PositiveTestCases))]
        public void DistinctBy_WithComparer_CyclicKeys_ReturnsTheFirstCycleInOrder(int count)
        {
            // Arrange.
            var source = Enumerable.ToArray(Enumerable.Range(1, count));
            var expected = Enumerable.Take(source, KeyCount);
            var comparer = CreateKeyComparer();

            // Act.
            var actual = source.DistinctBy(GetKey, comparer);

            // Assert.
            Assert.Equal(expected, actual);
            comparer.VerifyGetHashCodeCallsOnceForEach(source);
        }

        [Fact]
        public void DistinctBy_WithComparer_MixedValues_MatchesFirstItemsInGroupOrder()
        {
            // Arrange.
            var source = GenerateMixedValues();
            var expected = Enumerable.Select(Enumerable.GroupBy(source, GetKey), group => Enumerable.First(group));
            var comparer = EqualityComparer<long>.Default;

            // Act.
            var actual = source.DistinctBy(GetKey, comparer);

            // Assert.
            Assert.Equal(expected, actual);
        }

        #endregion

        #region Extended Logical Coverage

        [Fact]
        public void DistinctBy_WithOverlappingEnumerations_ShouldKeepSeparateKeys()
        {
            // Arrange.
            var source = new[] { "ab", "AC", "bc" };
            var expected = new[] { source[0], source[2] };
            var query = source.DistinctBy(item => item[0].ToString(), StringComparer.OrdinalIgnoreCase);

            // Act.
            using var first = query.GetEnumerator();
            Assert.True(first.MoveNext());
            var second = query.ToReadOnlyList();

            // Assert.
            Assert.Equal(expected, second);
            Assert.Equal(expected[0], first.Current);
            Assert.True(first.MoveNext());
            Assert.Equal(expected[1], first.Current);
            Assert.False(first.MoveNext());
            Assert.Equal(expected, query);
        }

        [Fact]
        public void DistinctBy_WithComparer_DuplicateKeys_ReadsTheSourceOnce()
        {
            // Arrange.
            IReadOnlyList<int> collection = new[] { 1, 2, 3, 4, 4 };
            var explosive = ExplosiveEnumerable.CreateNotExplosive(collection);
            Func<int, bool> keySelector = item => NumberParityFunction.IsEven(item);
            var keyComparer = MockEqualityComparer<bool>.Default;
            var expectedResult = new[] { collection[0], collection[1] };

            // Act.
            var actualResult = explosive.DistinctBy(keySelector, keyComparer);

            // Assert.
            Assert.Equal(expectedResult, actualResult);
            CustomAssert.True(explosive.VerifyOnceEnumerateWholeCollection(collection));
            keyComparer.VerifyGetHashCodeCallsOnceForEach(collection);
        }

        #endregion

        #region Helper Methods

        private static MockEqualityComparer<long> CreateKeyComparer()
        {
            var keys = Enumerable.Select(Enumerable.Range(0, KeyCount), key => (long) key);
            return MockEqualityComparer.SetupDefaultFor(keys);
        }

        #endregion
    }
}
