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
        private static readonly TimeSpan LifeTime = TimeSpan.FromHours(1);

        public TimeBasedConcurrentDictionaryTests()
        {
        }

        [Fact]
        public void TryGetValue_ReplacementDuringCleanup_PreservesEqualValue()
        {
            // Arrange.
            var now = DateTime.UtcNow;
            var expired = new Entry(now.AddDays(-1));
            var fresh = new Entry(now);
            var dictionary = new TimeBasedConcurrentDictionary<int, Entry>(LifeTime)
            {
                [1] = expired,
            };
            expired.OnRead = () => dictionary[1] = fresh;

            // Act.
            bool found = dictionary.TryGetValue(1, out var current);

            // Assert.
            Assert.True(found);
            Assert.Same(fresh, current);
        }

        [Fact]
        public void TryGetValue_ReplacementDuringFinalExpirationCheck_KeepsTheNewInstance()
        {
            // Arrange.
            var now = DateTime.UtcNow;
            var expired = new Entry(now.AddDays(-1));
            var fresh = new Entry(now);
            var dictionary = new TimeBasedConcurrentDictionary<int, Entry>(LifeTime)
            {
                [1] = expired,
            };
            expired.OnRead = () => expired.OnRead = () => dictionary[1] = fresh;

            // Act.
            bool found = dictionary.TryGetValue(1, out var current);

            // Assert.
            Assert.True(found);
            Assert.Same(fresh, current);
        }

        [Fact]
        public void AddOrUpdate_EqualReplacementDuringFactory_PreservesTheRefresh()
        {
            // Arrange.
            var now = DateTime.UtcNow;
            var initial = new Entry(now);
            var fresh = new Entry(now);
            var dictionary = new TimeBasedConcurrentDictionary<int, Entry>(LifeTime)
            {
                [1] = initial,
            };
            Entry Update(int key, Entry current)
            {
                if (ReferenceEquals(current, initial))
                {
                    initial.Created = now.AddDays(-1);
                    dictionary[key] = fresh;
                }
                return current;
            }

            // Act.
            var result = dictionary.AddOrUpdate(1, initial, Update);

            // Assert.
            Assert.Same(fresh, result);
            Assert.Same(fresh, dictionary[1]);
        }

        [Fact]
        public void Count_ReplacementThroughDictionaryInterface_KeepsFreshValue()
        {
            // Arrange.
            var now = DateTime.UtcNow;
            var expired = new Entry(now.AddDays(-1));
            var fresh = new Entry(now);
            IDictionary dictionary = new TimeBasedConcurrentDictionary<int, Entry>(LifeTime)
            {
                [1] = expired,
            };
            expired.OnRead = () => dictionary[1] = fresh;

            // Act.
            int count = dictionary.Count;

            // Assert.
            Assert.Equal(1, count);
            Assert.Same(fresh, dictionary[1]);
        }

        [Fact]
        public void ContainsKey_AnotherEntryExpires_RemovesItOnNextAccess()
        {
            // Arrange.
            var now = DateTime.UtcNow;
            var other = new Entry(now);
            var dictionary = new TimeBasedConcurrentDictionary<int, Entry>(LifeTime)
            {
                [1] = new Entry(now),
                [2] = other,
            };
            other.Created = now.AddDays(-1);

            // Act.
            bool found = dictionary.ContainsKey(1);
            other.Created = now;

            // Assert.
            Assert.True(found);
            Assert.False(dictionary.ContainsKey(2));
        }

        [Fact]
        public void AddOrUpdate_AbsentThenPresent_UsesOnlyTheMatchingFactory()
        {
            // Arrange.
            var now = DateTime.UtcNow;
            var first = new Entry(now);
            var second = new Entry(now, id: 2);
            var dictionary = new TimeBasedConcurrentDictionary<int, Entry>(LifeTime);

            // Act.
            var added = dictionary.AddOrUpdate(1, _ => first, (_, _) => throw new InvalidOperationException());
            var updated = dictionary.AddOrUpdate(
                1,
                _ => throw new InvalidOperationException(),
                (_, current) => ReferenceEquals(current, first) ? second : throw new InvalidOperationException()
            );

            // Assert.
            Assert.Same(first, added);
            Assert.Same(second, updated);
            Assert.Same(second, dictionary[1]);
        }

        [Fact]
        public async Task AddOrUpdate_ConcurrentWriteDuringFactory_RetriesWithNewValue()
        {
            // Arrange.
            var now = DateTime.UtcNow;
            var initial = new Entry(now);
            var fresh = new Entry(now, id: 2);
            var dictionary = new TimeBasedConcurrentDictionary<int, Entry>(LifeTime)
            {
                [1] = initial,
            };
            var entered = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            using var resume = new ManualResetEventSlim();
            Entry Update(int key, Entry current)
            {
                if (ReferenceEquals(current, initial))
                {
                    entered.SetResult(true);
                    if (!resume.Wait(TimeSpan.FromSeconds(10))) throw new TimeoutException();
                }
                return current;
            }

            // Act.
            var update = Task.Run(() => dictionary.AddOrUpdate(1, initial, Update));
            try
            {
                Assert.Same(entered.Task, await Task.WhenAny(entered.Task, Task.Delay(TimeSpan.FromSeconds(10))));
                dictionary[1] = fresh;
            }
            finally
            {
                resume.Set();
            }

            // Assert.
            Assert.Same(fresh, await update);
            Assert.Same(fresh, dictionary[1]);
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
    }
}
