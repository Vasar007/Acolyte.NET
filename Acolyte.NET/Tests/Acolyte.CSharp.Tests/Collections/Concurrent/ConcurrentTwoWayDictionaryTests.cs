using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Acolyte.Collections.Concurrent;
using Xunit;

namespace Acolyte.Tests.Collections.Concurrent
{
    public sealed class ConcurrentTwoWayDictionaryTests
    {
        private const string Key = "a";
        private const string OtherKey = "b";
        private const int Value = 1;
        private const int OtherValue = 2;

        private readonly ConcurrentTwoWayDictionary<string, int> _dictionary;

        public ConcurrentTwoWayDictionaryTests()
        {
            _dictionary = new ConcurrentTwoWayDictionary<string, int>(StringComparer.OrdinalIgnoreCase)
            {
                { Key, Value },
            };
        }

        #region Add Tests

        [Fact]
        public void Add_ClearBetweenInsertions_LeavesBothMapsEmpty()
        {
            // Arrange, Act & Assert.
            AssertClearDuringWrite(dictionary => dictionary.Add(Key, Value));
        }

        [Fact]
        public void GetOrAddValue_ClearBetweenInsertions_LeavesBothMapsEmpty()
        {
            // Arrange, Act & Assert.
            AssertClearDuringWrite(
                dictionary => dictionary.GetOrAddValue(Key, _ => Value, TwoWayDictionaryAddFlags.None)
            );
        }

        [Fact]
        public void Add_DuplicateKey_RejectsTheNewValue()
        {
            // Arrange.
            string equivalentKey = Key.ToUpperInvariant();

            // Act & Assert.
            Assert.Throws<InvalidOperationException>(() => _dictionary.Add(equivalentKey, OtherValue));
            AssertOriginalPair();
        }

        [Fact]
        public void Add_DuplicateValue_DoesNotLeaveARemovableKey()
        {
            // Act.
            var error = Record.Exception(() => _dictionary.Add(OtherKey, Value));
            bool hadOtherKey = _dictionary.ContainsKey(OtherKey);
            _dictionary.RemoveByKey(OtherKey);

            // Assert.
            AssertOriginalPair();
            Assert.False(hadOtherKey);
            Assert.IsType<InvalidOperationException>(error);
        }

        [Fact]
        public void Add_DuplicatePair_RejectsThePair()
        {
            // Act & Assert.
            Assert.Throws<ArgumentException>(() => _dictionary.Add(Key, Value));
            AssertOriginalPair();
        }

        [Fact]
        public void Add_DuplicateValue_NeverPublishesTheRejectedKey()
        {
            // Arrange.
            var comparer = new ValueComparer();
            var dictionary = new ConcurrentTwoWayDictionary<string, int>(comparer)
            {
                { Key, Value },
            };
            bool sawRejectedKey = false;
            bool checkedReverseMap = false;
            comparer.OnHash = () =>
            {
                checkedReverseMap = true;
                sawRejectedKey |= dictionary.ContainsKey(OtherKey);
            };

            // Act.
            var error = Record.Exception(() => dictionary.Add(OtherKey, Value));

            // Assert.
            Assert.True(checkedReverseMap, "The comparer did not observe the reverse lookup.");
            Assert.False(sawRejectedKey);
            Assert.IsType<InvalidOperationException>(error);
        }

        [Fact]
        public void Add_ReverseInsertionFails_RemovesTheForwardEntry()
        {
            // Arrange.
            var comparer = new ValueComparer();
            var dictionary = new ConcurrentTwoWayDictionary<string, int>(comparer);
            var failure = new InvalidOperationException();
            comparer.OnHash = () =>
            {
                if (dictionary.ContainsKey(Key))
                {
                    throw failure;
                }
            };

            // Act.
            var error = Record.Exception(() => dictionary.Add(Key, Value));
            comparer.OnHash = null;

            // Assert.
            Assert.Same(failure, error);
            Assert.False(dictionary.ContainsKey(Key));
            Assert.False(dictionary.ContainsValue(Value));
        }

        #endregion

        #region GetOrAdd Tests

        [Fact]
        public void GetOrAddValue_DuplicateValue_ThrowsAndKeepsBothDirections()
        {
            // Act & Assert.
            Assert.Throws<ArgumentException>(
                "value",
                () => _dictionary.GetOrAddValue(OtherKey, _ => Value, TwoWayDictionaryAddFlags.None)
            );
            AssertOriginalPair();
        }

        [Fact]
        public void GetOrAddKey_DuplicateKey_ThrowsAndKeepsBothDirections()
        {
            // Arrange.
            string equivalentKey = Key.ToUpperInvariant();

            // Act & Assert.
            Assert.Throws<ArgumentException>(
                "key",
                () => _dictionary.GetOrAddKey(OtherValue, _ => equivalentKey, TwoWayDictionaryAddFlags.Blocking)
            );
            AssertOriginalPair();
        }

        [Fact]
        public void GetOrAddKey_NullFactoryResult_LeavesNoReverseEntry()
        {
            // Act & Assert.
            Assert.Throws<ArgumentNullException>(
                () => _dictionary.GetOrAddKey(OtherValue, _ => null!, TwoWayDictionaryAddFlags.None)
            );
            AssertOriginalPair();
        }

        [Fact]
        public void GetOrAddValue_FactoryAddsTheSource_ReturnsTheStoredValue()
        {
            // Arrange.
            const int discardedValue = 3;

            int CreateValue(string key)
            {
                _dictionary.Add(key, OtherValue);
                return discardedValue;
            }

            // Act.
            int result = _dictionary.GetOrAddValue(OtherKey, CreateValue, TwoWayDictionaryAddFlags.None);

            // Assert.
            Assert.Equal(OtherValue, result);
            Assert.Equal(OtherKey, _dictionary[OtherValue]);
            Assert.False(_dictionary.ContainsValue(discardedValue));
        }

        [Fact]
        public void GetOrAdd_SafeCollision_WarnsAndReturnsTheTargetWithoutAddingIt()
        {
            // Arrange.
            using var output = new StringWriter();
            using var listener = new TextWriterTraceListener(output);
            Trace.Listeners.Add(listener);
            try
            {
                // Act.
                int value = _dictionary.GetOrAddValue(OtherKey, _ => Value, TwoWayDictionaryAddFlags.Safe);
                string valueWarning = output.ToString();
                output.GetStringBuilder().Clear();
                string key = _dictionary.GetOrAddKey(OtherValue, _ => Key, TwoWayDictionaryAddFlags.BlockingSafe);
                string keyWarning = output.ToString();

                // Assert.
                Assert.Equal(Value, value);
                Assert.Equal(Key, key);
                Assert.Contains($"[{OtherKey}]", valueWarning);
                Assert.Contains($"[{OtherValue}]", keyWarning);
                AssertOriginalPair();
            }
            finally
            {
                Trace.Listeners.Remove(listener);
            }
        }

        [Fact]
        public void GetOrAddValue_NonBlockingDisposable_LeavesOwnershipWithTheCaller()
        {
            // Arrange.
            using var stream = new MemoryStream();
            var dictionary = new ConcurrentTwoWayDictionary<string, MemoryStream>();
            var add = () => dictionary.GetOrAddValue(Key, _ => stream, TwoWayDictionaryAddFlags.None);

            // Act & Assert.
            Assert.Throws<NotSupportedException>(() => dictionary.Add(Key, stream));
            Assert.Throws<NotSupportedException>(add);
            Assert.True(stream.CanRead);
            Assert.Empty(dictionary);
            Assert.Same(stream, dictionary.GetOrAddValue(Key, _ => stream, TwoWayDictionaryAddFlags.Blocking));
            Assert.Equal(Key, dictionary[stream]);
        }

        #endregion

        #region Helper Methods

        private static void AssertClearDuringWrite(Action<ConcurrentTwoWayDictionary<string, int>> add)
        {
            var comparer = new ValueComparer();
            var dictionary = new ConcurrentTwoWayDictionary<string, int>(comparer);

            void AddWithConcurrentClear(Func<int> startClear)
            {
                comparer.OnHash = () =>
                {
                    if (!dictionary.ContainsKey(Key)) return;

                    // The forward entry exists, but the reverse insertion still needs its hash.
                    comparer.OnHash = null;
                    startClear();
                };
                add(dictionary);
            }

            ConcurrentWrite.Run(Value, AddWithConcurrentClear, dictionary.Clear);

            Assert.False(dictionary.ContainsKey(Key));
            Assert.False(dictionary.ContainsValue(Value));
        }

        private void AssertOriginalPair()
        {
            Assert.Equal(Value, _dictionary[Key]);
            Assert.Equal(Key, _dictionary[Value]);
            Assert.False(_dictionary.ContainsKey(OtherKey));
            Assert.False(_dictionary.ContainsValue(OtherValue));
        }

        private sealed class ValueComparer : IEqualityComparer<int>
        {
            public Action? OnHash { get; set; }

            public ValueComparer()
            {
            }

            public bool Equals(int x, int y)
            {
                return x == y;
            }

            public int GetHashCode(int obj)
            {
                OnHash?.Invoke();
                return obj;
            }
        }

        #endregion
    }
}
