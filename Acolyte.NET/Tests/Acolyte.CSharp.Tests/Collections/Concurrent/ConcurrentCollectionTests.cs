using System;
using System.Collections.Generic;
using System.Threading;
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
            const int lastItem = 2;

            static IEnumerable<int> GetItems(Func<int> getLastItem)
            {
                yield return 1;
                yield return getLastItem();
            }

            // Act.
            RunDuringWrite(lastItem, next => set.AddRange(GetItems(next)), set.Clear);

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
            RunDuringWrite(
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

            // Act.
            RunDuringWrite(
                Value,
                next => dictionary.GetOrAddValue(Key, _ => next(), flags),
                () => result = dictionary.GetOrAddValue(Key, _ => throw new InvalidOperationException(), flags)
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

            // Act.
            RunDuringWrite(
                Key,
                next => dictionary.GetOrAddKey(Value, _ => next(), flags),
                () => result = dictionary.GetOrAddKey(Value, _ => throw new InvalidOperationException(), flags)
            );

            // Assert.
            Assert.Equal(Key, result);
            Assert.Equal(Value, dictionary[Key]);
        }

        #endregion

        #region Helper Methods

        internal static void RunDuringWrite<T>(T item, Action<Func<T>> write, Action competingOperation)
        {
            Exception? error = null;
            var worker = new Thread(() => error = Record.Exception(competingOperation))
            {
                IsBackground = true,
            };
            var timeout = TimeSpan.FromSeconds(10);

            T StartWorker()
            {
                worker.Start();
                // Keep the writer inside its lock until the worker blocks or finishes.
                Assert.True(
                    SpinWait.SpinUntil(
                        () => worker.ThreadState.HasFlag(ThreadState.WaitSleepJoin) || !worker.IsAlive,
                        timeout
                    )
                );
                return item;
            }

            write(StartWorker);
            Assert.True(worker.Join(timeout));
            Assert.Null(error);
        }

        #endregion
    }
}
