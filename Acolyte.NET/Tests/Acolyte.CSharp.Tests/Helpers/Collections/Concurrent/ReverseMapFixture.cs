using System;
using System.Collections.Generic;
using Acolyte.Collections.Concurrent;
using Acolyte.Tests.Collections.Concurrent;

namespace Acolyte.Tests.Helpers.Collections.Concurrent
{
    internal sealed class ReverseMapFixture
    {
        private readonly ValueComparer _comparer = new ValueComparer();

        public ConcurrentTwoWayDictionary<string, int> Dictionary { get; }
        public bool CheckedReverseMap { get; private set; }
        public bool SawRejectedKey { get; private set; }

        public ReverseMapFixture()
        {
            Dictionary = new ConcurrentTwoWayDictionary<string, int>(_comparer);
        }

        public void ObserveRejectedKey(string key)
        {
            _comparer.OnHash = () =>
            {
                CheckedReverseMap = true;
                SawRejectedKey |= Dictionary.ContainsKey(key);
            };
        }

        public void FailReverseInsertion(string key, Exception failure)
        {
            OnReverseInsertion(key, () => throw failure);
        }

        public void WriteWithConcurrentClear(string key, Action write)
        {
            void WriteWhileClearing(Action startClear)
            {
                OnReverseInsertion(key, startClear);
                write();
            }

            ConcurrentWrite.Run(WriteWhileClearing, Dictionary.Clear);
        }

        private void OnReverseInsertion(string key, Action action)
        {
            _comparer.OnHash = () =>
            {
                // Skip the duplicate lookup before the forward entry exists.
                if (!Dictionary.ContainsKey(key)) return;

                _comparer.OnHash = null;
                action();
            };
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
    }
}
