using System;
using System.Collections;
using System.Threading;
using System.Threading.Tasks;
using Acolyte.Collections.Concurrent;
using Acolyte.Common;
using Xunit;

namespace Acolyte.Tests.Collections.Concurrent
{
    public sealed class TimeBasedConcurrentDictionaryTests
    {
        private const int Key = 1;
        private const int OtherKey = 2;
        private static readonly TimeSpan LifeTime = TimeSpan.FromHours(1);

        private readonly DateTime _now;
        private readonly DateTime _expiredEntryCreated;

        public TimeBasedConcurrentDictionaryTests()
        {
            _now = DateTime.UtcNow;
            _expiredEntryCreated = _now.AddDays(-1);
        }

        #region TryGetValue Tests

        [Theory]
        [ClassData(typeof(ExpirationCheckCases))]
        public void TryGetValue_EqualReplacementDuringCleanup_KeepsTheNewInstance(ExpirationCheck phase)
        {
            // Arrange.
            var expired = new Entry(_expiredEntryCreated);
            var fresh = new Entry(_now);
            var dictionary = CreateDictionary(expired);

            void ReplaceEntry()
            {
                dictionary[Key] = fresh;
            }

            expired.OnRead = phase switch
            {
                ExpirationCheck.CleanupScan => ReplaceEntry,
                ExpirationCheck.BeforeRemoval => () => expired.OnRead = ReplaceEntry,
                _ => throw new ArgumentOutOfRangeException(nameof(phase)),
            };

            // Act.
            bool found = dictionary.TryGetValue(Key, out var current);

            // Assert.
            Assert.True(found);
            Assert.Same(fresh, current);
        }

        #endregion

        #region Count Tests

        [Fact]
        public void Count_ReplacementThroughDictionaryInterface_KeepsFreshValue()
        {
            // Arrange.
            var expired = new Entry(_expiredEntryCreated);
            var fresh = new Entry(_now);
            IDictionary dictionary = CreateDictionary(expired);
            expired.OnRead = () => dictionary[Key] = fresh;

            // Act.
            int count = dictionary.Count;

            // Assert.
            Assert.Equal(1, count);
            Assert.Same(fresh, dictionary[Key]);
        }

        #endregion

        #region ContainsKey Tests

        [Fact]
        public void ContainsKey_AnotherEntryExpires_RemovesItOnNextAccess()
        {
            // Arrange.
            var other = new Entry(_now);
            var dictionary = new TimeBasedConcurrentDictionary<int, Entry>(LifeTime)
            {
                [Key] = new Entry(_now),
                [OtherKey] = other,
            };
            other.Created = _expiredEntryCreated;

            // Act.
            bool found = dictionary.ContainsKey(Key);
            // Restore the timestamp so the next lookup cannot hide a missed removal.
            other.Created = _now;

            // Assert.
            Assert.True(found);
            Assert.False(dictionary.ContainsKey(OtherKey));
        }

        #endregion

        #region AddOrUpdate Tests

        [Fact]
        public void AddOrUpdate_EqualReplacementDuringFactory_PreservesTheRefresh()
        {
            // Arrange.
            var initial = new Entry(_now);
            var fresh = new Entry(_now);
            var dictionary = CreateDictionary(initial);

            Entry Update(int key, Entry current)
            {
                if (ReferenceEquals(current, initial))
                {
                    initial.Created = _expiredEntryCreated;
                    dictionary[key] = fresh;
                }
                return current;
            }

            // Act.
            var result = dictionary.AddOrUpdate(Key, initial, Update);

            // Assert.
            Assert.Same(fresh, result);
            Assert.Same(fresh, dictionary[Key]);
        }

        [Fact]
        public void AddOrUpdate_AbsentThenPresent_UsesOnlyTheMatchingFactory()
        {
            // Arrange.
            var first = new Entry(_now);
            var second = new Entry(_now, id: 2);
            var dictionary = new TimeBasedConcurrentDictionary<int, Entry>(LifeTime);

            // Act.
            var added = dictionary.AddOrUpdate(
                Key,
                _ => first,
                (_, _) => throw new InvalidOperationException("The update factory ran for an absent key.")
            );
            var updated = dictionary.AddOrUpdate(
                Key,
                _ => throw new InvalidOperationException("The add factory ran for an existing key."),
                (_, current) =>
                {
                    Assert.Same(first, current);
                    return second;
                }
            );

            // Assert.
            Assert.Same(first, added);
            Assert.Same(second, updated);
            Assert.Same(second, dictionary[Key]);
        }

        [Fact]
        public async Task AddOrUpdate_ConcurrentWriteDuringFactory_RetriesWithNewValue()
        {
            // Arrange.
            var initial = new Entry(_now);
            var fresh = new Entry(_now, id: 2);
            var dictionary = CreateDictionary(initial);
            var timeout = TimeSpan.FromSeconds(10);
            var factoryEntered = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            using var writeCompleted = new ManualResetEventSlim();
            int factoryCalls = 0;

            Entry Update(int key, Entry current)
            {
                Assert.Equal(Key, key);
                if (++factoryCalls == 1)
                {
                    Assert.Same(initial, current);
                    factoryEntered.SetResult(true);
                    Assert.True(
                        writeCompleted.Wait(timeout),
                        $"The concurrent write did not finish within {timeout} while the factory waited."
                    );
                }
                else
                {
                    Assert.Equal(2, factoryCalls);
                    Assert.Same(fresh, current);
                }

                return current;
            }

            // Act.
            var update = Task.Factory.StartNew(
                () => dictionary.AddOrUpdate(Key, initial, Update),
                CancellationToken.None,
                TaskCreationOptions.LongRunning,
                TaskScheduler.Default
            );
            try
            {
                var first = await Task.WhenAny(factoryEntered.Task, update, Task.Delay(timeout));
                if (first == update)
                {
                    await update;
                    Assert.Fail("AddOrUpdate completed without calling the update factory.");
                }

                Assert.True(first == factoryEntered.Task, $"The update factory did not start within {timeout}.");
                dictionary[Key] = fresh;
            }
            finally
            {
                writeCompleted.Set();
            }

            // Assert.
            var completed = await Task.WhenAny(update, Task.Delay(timeout));
            Assert.True(completed == update, $"AddOrUpdate did not finish within {timeout} after the write.");
            Assert.Same(fresh, await update);
            Assert.Equal(2, factoryCalls);
            Assert.Same(fresh, dictionary[Key]);
        }

        #endregion

        #region Helper Methods

        private static TimeBasedConcurrentDictionary<int, Entry> CreateDictionary(Entry initial)
        {
            return new TimeBasedConcurrentDictionary<int, Entry>(LifeTime)
            {
                [Key] = initial,
            };
        }

        private sealed class Entry : IHaveCreationTime
        {
            private readonly int _id;

            public DateTime Created { get; set; }
            public Action? OnRead { get; set; }

            public DateTime CreationTimeUtc
            {
                get
                {
                    var onRead = OnRead;
                    OnRead = null;
                    onRead?.Invoke();
                    return Created;
                }
            }

            public Entry(DateTime created, int id = 1)
            {
                Created = created;
                _id = id;
            }

            public override bool Equals(object? obj)
            {
                return obj is Entry other && other._id == _id;
            }

            public override int GetHashCode()
            {
                return _id;
            }
        }

        #endregion
    }
}
