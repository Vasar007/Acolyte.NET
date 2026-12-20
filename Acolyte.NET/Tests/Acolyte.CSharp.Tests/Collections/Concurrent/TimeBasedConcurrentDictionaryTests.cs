using System;
using System.Collections;
using System.Threading.Tasks;
using Acolyte.Collections.Concurrent;
using Acolyte.Tests.Helpers.Stubs.Expiration;
using Xunit;

namespace Acolyte.Tests.Collections.Concurrent
{
    public sealed class TimeBasedConcurrentDictionaryTests
    {
        private const int Key = 1;
        private const int OtherKey = 2;
        private const int EntryId = 1;
        private const int OtherEntryId = 2;
        private const int CallsAfterRetry = 2;
        private static readonly TimeSpan OneTick = TimeSpan.FromTicks(1);

        private readonly ExpirationFixture _fixture;

        public TimeBasedConcurrentDictionaryTests()
        {
            _fixture = new ExpirationFixture(
                lifeTime: TimeSpan.FromHours(1),
                expiredEntryAge: TimeSpan.FromDays(1)
            );
        }

        #region TimeProvider Tests

        [Fact]
        public void TimeProvider_DefaultsToSystem()
        {
            var dictionary = new TimeBasedConcurrentDictionary<int, Entry>(TimeSpan.Zero);

            Assert.Same(TimeProvider.System, dictionary.TimeProvider);
        }

        [Fact]
        public void TimeProvider_RejectsNull()
        {
            Assert.Throws<ArgumentNullException>("value", () =>
                new TimeBasedConcurrentDictionary<int, Entry>(TimeSpan.Zero) { TimeProvider = null! });
        }

        #endregion

        #region TryGetValue Tests

        [Fact]
        public void TryGetValue_ExpiresOnlyAfterTheLastTickOfTheLifetime()
        {
            var dictionary = _fixture.Dictionary;
            var entry = new Entry(_fixture.Now, EntryId);
            dictionary[Key] = entry;

            _fixture.Advance(dictionary.LifeTime);
            Assert.True(dictionary.TryGetValue(Key, out var current));
            Assert.Same(entry, current);

            _fixture.Advance(OneTick);
            Assert.False(dictionary.TryGetValue(Key, out _));
        }

        [Fact]
        public void TryGetValue_ClockAdvancesAfterReplacement_RechecksAtTheStartTime()
        {
            // Arrange.
            var dictionary = _fixture.Dictionary;
            var expired = new Entry(_fixture.ExpiredEntryCreated, EntryId);
            var replacement = new Entry(_fixture.Now - dictionary.LifeTime, EntryId);
            dictionary[Key] = expired;
            expired.OnExpirationCheck(ExpirationCheck.BeforeRemoval, () =>
            {
                dictionary[Key] = replacement;
                _fixture.Advance(OneTick);
            });

            // Act.
            bool found = dictionary.TryGetValue(Key, out var current);

            // Assert.
            Assert.True(found);
            Assert.Same(replacement, current);
            Assert.False(dictionary.ContainsKey(Key));
        }

        [Theory]
        [ClassData(typeof(ExpirationCheckCases))]
        public void TryGetValue_EqualReplacementDuringCleanup_KeepsTheNewInstance(ExpirationCheck phase)
        {
            // Arrange.
            var expired = new Entry(_fixture.ExpiredEntryCreated, EntryId);
            var fresh = new Entry(_fixture.Now, expired.Id);
            Assert.Equal(expired, fresh);
            var dictionary = _fixture.Dictionary;
            dictionary[Key] = expired;
            expired.OnExpirationCheck(phase, () => dictionary[Key] = fresh);

            // Act.
            bool found = dictionary.TryGetValue(Key, out var current);

            // Assert.
            Assert.True(found);
            Assert.Same(fresh, current);
        }

        #endregion

        #region Count Tests

        [Fact]
        public void Count_ClockAdvancesDuringScan_UsesTheStartTimeForEveryEntry()
        {
            // Arrange.
            var dictionary = _fixture.Dictionary;
            var first = new Entry(_fixture.Now, EntryId);
            var second = new Entry(_fixture.Now, OtherEntryId);
            dictionary[Key] = first;
            dictionary[OtherKey] = second;
            _fixture.Advance(dictionary.LifeTime);
            first.OnExpirationCheck(ExpirationCheck.CleanupScan, () => _fixture.Advance(OneTick));
            second.OnExpirationCheck(ExpirationCheck.CleanupScan, () => _fixture.Advance(OneTick));

            // Act.
            int count = dictionary.Count;

            // Assert.
            Assert.Equal(2, count);
            Assert.Empty(dictionary);
        }

        [Fact]
        public void Count_ReplacementThroughDictionaryInterface_KeepsFreshValue()
        {
            // Arrange.
            var expired = new Entry(_fixture.ExpiredEntryCreated, EntryId);
            var fresh = new Entry(_fixture.Now, expired.Id);
            Assert.Equal(expired, fresh);
            var dictionary = _fixture.Dictionary;
            dictionary[Key] = expired;
            IDictionary view = dictionary;
            expired.OnExpirationCheck(ExpirationCheck.CleanupScan, () => view[Key] = fresh);

            // Act.
            int count = view.Count;

            // Assert.
            Assert.Equal(1, count);
            Assert.Same(fresh, view[Key]);
        }

        #endregion

        #region ContainsKey Tests

        [Fact]
        public void ContainsKey_AnotherEntryExpires_RemovesItOnNextAccess()
        {
            // Arrange.
            var other = new Entry(_fixture.Now, EntryId);
            var dictionary = _fixture.Dictionary;
            dictionary[Key] = new Entry(_fixture.Now, EntryId);
            dictionary[OtherKey] = other;
            other.Created = _fixture.ExpiredEntryCreated;

            // Act.
            bool found = dictionary.ContainsKey(Key);
            // Restore the timestamp so the next lookup cannot hide a missed removal.
            other.Created = _fixture.Now;

            // Assert.
            Assert.True(found);
            Assert.False(dictionary.ContainsKey(OtherKey));
        }

        #endregion

        #region AddOrUpdate Tests

        [Fact]
        public void AddOrUpdate_ArgumentReachesBothFactoriesAndTheRetry()
        {
            var dictionary = _fixture.Dictionary;
            var initial = new Entry(_fixture.Now, EntryId);
            var replacement = new Entry(_fixture.Now, EntryId);
            var final = new Entry(_fixture.Now, OtherEntryId);
            int calls = 0;

            var added = dictionary.AddOrUpdate(
                Key,
                static (_, entry) => entry,
                static (_, _, _) => throw new InvalidOperationException(),
                initial
            );
            var updated = dictionary.AddOrUpdate(
                Key,
                static (_, _) => throw new InvalidOperationException(),
                (key, current, argument) =>
                {
                    Assert.Equal(Key, key);
                    Assert.Same(final, argument);
                    if (++calls == 1)
                    {
                        Assert.Same(initial, current);
                        dictionary[key] = replacement;
                    }
                    else
                    {
                        Assert.Same(replacement, current);
                    }

                    return argument;
                },
                final
            );

            Assert.Same(initial, added);
            Assert.Equal(CallsAfterRetry, calls);
            Assert.Same(final, updated);
            Assert.Same(final, dictionary[Key]);
        }

        [Fact]
        public void AddOrUpdate_EqualReplacementDuringFactory_PreservesTheRefresh()
        {
            // Arrange.
            var initial = new Entry(_fixture.Now, EntryId);
            var fresh = new Entry(_fixture.Now, initial.Id);
            Assert.Equal(initial, fresh);
            var dictionary = _fixture.Dictionary;
            dictionary[Key] = initial;

            Entry Update(int key, Entry current)
            {
                if (ReferenceEquals(current, initial))
                {
                    initial.Created = _fixture.ExpiredEntryCreated;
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
            var first = new Entry(_fixture.Now, EntryId);
            var second = new Entry(_fixture.Now, OtherEntryId);
            var dictionary = _fixture.Dictionary;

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
            var initial = new Entry(_fixture.Now, EntryId);
            var fresh = new Entry(_fixture.Now, OtherEntryId);
            var dictionary = _fixture.Dictionary;
            dictionary[Key] = initial;
            var gate = new UpdateFactoryGate();
            int factoryCalls = 0;

            Entry Update(int key, Entry current)
            {
                Assert.Equal(Key, key);
                if (++factoryCalls == 1)
                {
                    Assert.Same(initial, current);
                    gate.WaitForWrite();
                }
                else
                {
                    Assert.Equal(CallsAfterRetry, factoryCalls);
                    Assert.Same(fresh, current);
                }

                return current;
            }

            // Act.
            var result = await gate.RunAsync(
                () => dictionary.AddOrUpdate(Key, initial, Update),
                () => dictionary[Key] = fresh
            );

            // Assert.
            Assert.Same(fresh, result);
            Assert.Equal(CallsAfterRetry, factoryCalls);
            Assert.Same(fresh, dictionary[Key]);
        }

        #endregion
    }
}
