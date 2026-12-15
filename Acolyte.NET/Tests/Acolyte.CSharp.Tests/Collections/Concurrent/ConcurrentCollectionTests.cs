using System;
using System.Collections.Generic;
using Acolyte.Collections.Concurrent;
using Xunit;

namespace Acolyte.Tests.Collections.Concurrent
{
    public sealed class ConcurrentCollectionTests
    {
        private const string Key = "a";
        private const int Value = 1;

        public ConcurrentCollectionTests()
        {
        }

        #region Clear Tests

        [Fact]
        public void Clear_DuringAddRange_RemovesTheWholeRange()
        {
            // Arrange.
            var set = new ConcurrentHashSet<int>();
            const int firstItem = 1;
            const int lastItem = 2;

            static IEnumerable<int> GetItems(Func<int> getLastItem)
            {
                yield return firstItem;
                yield return getLastItem();
            }

            // Act.
            ConcurrentWrite.Run(lastItem, next => set.AddRange(GetItems(next)), set.Clear);

            // Assert.
            Assert.Empty(set);
            Assert.True(set.Add(lastItem));
            Assert.Contains(lastItem, set);
        }

        [Fact]
        public void Clear_DuringBlockingFactory_RemovesBothDirections()
        {
            // Arrange.
            var dictionary = new ConcurrentTwoWayDictionary<string, int>();

            // Act.
            ConcurrentWrite.Run(
                Value,
                next => dictionary.GetOrAddValue(Key, _ => next(), TwoWayDictionaryAddFlags.Blocking),
                dictionary.Clear
            );

            // Assert.
            Assert.False(dictionary.ContainsKey(Key));
            Assert.False(dictionary.ContainsValue(Value));
            dictionary.Add(Key, Value);
            Assert.Equal(Key, dictionary[Value]);
            Assert.Equal(Value, dictionary[Key]);
        }

        #endregion

        #region Blocking Factory Tests

        [Fact]
        public void GetOrAddValue_WhenAnotherFactoryHoldsTheLock_UsesItsResult()
        {
            // Arrange.
            const TwoWayDictionaryAddFlags flags = TwoWayDictionaryAddFlags.Blocking;
            var dictionary = new ConcurrentTwoWayDictionary<string, int>();
            int result = default;

            static int UnexpectedFactory(string key)
            {
                throw new InvalidOperationException($"The second factory ran for key '{key}'.");
            }

            // Act.
            ConcurrentWrite.Run(
                Value,
                next => dictionary.GetOrAddValue(Key, _ => next(), flags),
                () => result = dictionary.GetOrAddValue(Key, UnexpectedFactory, flags)
            );

            // Assert.
            Assert.Equal(Value, result);
            Assert.Equal(Key, dictionary[Value]);
        }

        [Fact]
        public void GetOrAddKey_WhenAnotherFactoryHoldsTheLock_UsesItsResult()
        {
            // Arrange.
            const TwoWayDictionaryAddFlags flags = TwoWayDictionaryAddFlags.BlockingSafe;
            var dictionary = new ConcurrentTwoWayDictionary<string, int>();
            string? result = null;

            static string UnexpectedFactory(int value)
            {
                throw new InvalidOperationException($"The second factory ran for value {value}.");
            }

            // Act.
            ConcurrentWrite.Run(
                Key,
                next => dictionary.GetOrAddKey(Value, _ => next(), flags),
                () => result = dictionary.GetOrAddKey(Value, UnexpectedFactory, flags)
            );

            // Assert.
            Assert.Equal(Key, result);
            Assert.Equal(Value, dictionary[Key]);
        }

        #endregion
    }
}
