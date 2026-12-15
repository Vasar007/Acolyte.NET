using System;
using System.Collections.Generic;
using Acolyte.Functions;
using Acolyte.Linq;
using Acolyte.Tests.Cases.Parameterized;
using Acolyte.Tests.Collections;
using Acolyte.Tests.Creators;
using Xunit;
using Enumerable = System.Linq.Enumerable;

namespace Acolyte.Tests.Linq.DistinctBy
{
    public sealed partial class DistinctByTests
    {
        private const int KeyCount = 50;

        public DistinctByTests()
        {
        }

        #region Null Values

        [Fact]
        public void DistinctBy_ForNullValue_ShouldFail()
        {
            // Arrange.
            const IEnumerable<int>? nullValue = null;
            Func<int, bool> discardKeySelector = DiscardFunction<int, bool>.Instance;

            // Act & Assert.
            Assert.Throws<ArgumentNullException>(
                "source", () => nullValue!.DistinctBy(discardKeySelector)
            );
        }

        [Fact]
        public void DistinctBy_ForNullKeySelector_ShouldFail()
        {
            // Arrange.
            IEnumerable<int> emptyCollection = EnumerableHelper.Empty<int>();
            const Func<int, bool>? keySelector = null;

            // Act & Assert.
            Assert.Throws<ArgumentNullException>(
                "keySelector", () => emptyCollection.DistinctBy(keySelector!)
            );
        }

        #endregion

        #region Empty Values

        [Fact]
        public void DistinctBy_ForEmptyCollection_ShouldDoNothing()
        {
            // Arrange.
            IEnumerable<int> emptyCollection = EnumerableHelper.Empty<int>();
            Func<int, bool> keySelector = item => NumberParityFunction.IsEven(item);

            // Act.
            var actualResult = emptyCollection.DistinctBy(keySelector);

            // Assert.
            Assert.Equal(emptyCollection, actualResult);
        }

        #endregion

        #region First Item Per Key

        [Fact]
        public void DistinctBy_UniqueKeys_PreservesSourceOrder()
        {
            // Arrange.
            var source = new[] { 3, 1, 2 };

            // Act.
            var actual = source.DistinctBy(GetKey);

            // Assert.
            Assert.Equal(source, actual);
        }

        [Theory]
        [ClassData(typeof(PositiveTestCases))]
        public void DistinctBy_CyclicKeys_ReturnsTheFirstCycleInOrder(int count)
        {
            // Arrange.
            var source = Enumerable.ToArray(Enumerable.Range(1, count));
            var expected = Enumerable.Take(source, KeyCount);

            // Act.
            var actual = source.DistinctBy(GetKey);

            // Assert.
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void DistinctBy_MixedValues_MatchesFirstItemsInGroupOrder()
        {
            // Arrange.
            var source = GenerateMixedValues();
            var expected = Enumerable.Select(Enumerable.GroupBy(source, GetKey), group => Enumerable.First(group));

            // Act.
            var actual = source.DistinctBy(GetKey);

            // Assert.
            Assert.Equal(expected, actual);
        }

        #endregion

        #region Extended Logical Coverage

        [Fact]
        public void DistinctBy_AfterReadingOneItem_RestartsFromTheFirstKey()
        {
            // Arrange.
            var source = new[] { 3, 5, 4, 2 };
            var expected = new[] { source[0], source[2] };
            var query = source.DistinctBy(NumberParityFunction.IsEven);

            // Act.
            bool hasItems = Enumerable.Any(query);
            var firstPass = Enumerable.ToArray(query);
            var secondPass = Enumerable.ToArray(query);

            // Assert.
            Assert.True(hasItems);
            Assert.Equal(expected, firstPass);
            Assert.Equal(expected, secondPass);
        }

        [Fact]
        public void DistinctBy_DuplicateKeys_ReadsTheSourceOnce()
        {
            // Arrange.
            IReadOnlyList<int> collection = new[] { 1, 2, 3, 4, 4 };
            var explosive = ExplosiveEnumerable.CreateNotExplosive(collection);
            Func<int, bool> keySelector = item => NumberParityFunction.IsEven(item);
            var expectedResult = new[] { collection[0], collection[1] };

            // Act.
            var actualResult = explosive.DistinctBy(keySelector).ToReadOnlyList();

            // Assert.
            CustomAssert.True(explosive.VerifyOnceEnumerateWholeCollection(collection));
            Assert.Equal(expectedResult, actualResult);
        }

        #endregion

        #region Helper Methods

        private static long GetKey(int item) => Math.Abs((long) item) % KeyCount;

        private static IReadOnlyList<int> GenerateMixedValues()
        {
            const int seed = 127;
            return TestDataCreator.CreateRandomInt32List(new Random(seed));
        }

        #endregion
    }
}
