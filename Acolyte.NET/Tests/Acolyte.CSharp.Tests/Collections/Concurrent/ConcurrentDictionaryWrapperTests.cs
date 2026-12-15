using Acolyte.Collections.Concurrent;
using Xunit;

namespace Acolyte.Tests.Collections.Concurrent
{
    public sealed class ConcurrentDictionaryWrapperTests
    {
        private const string Key = "item";
        private const int Initial = 5;
        private const int Increment = 3;

        private readonly IConcurrentDictionary<string, int> _dictionary;

        public ConcurrentDictionaryWrapperTests()
        {
            _dictionary = new ConcurrentDictionaryWrapper<string, int>();
        }

        [Fact]
        public void GetOrAdd_WithFactoryArgument_PreservesTheFirstValue()
        {
            int added = _dictionary.GetOrAdd(Key, (_, value) => value, Initial);
            int existing = _dictionary.GetOrAdd(Key, (_, value) => value, Increment);

            Assert.Equal(Initial, added);
            Assert.Equal(Initial, existing);
        }

        [Fact]
        public void AddOrUpdate_WithFactoryArgument_PassesTheStoredValueToTheUpdate()
        {
            int added = _dictionary.AddOrUpdate(Key, (_, value) => value, (_, old, delta) => old + delta, Initial);
            int updated = _dictionary.AddOrUpdate(Key, (_, value) => value, (_, old, delta) => old + delta, Increment);

            Assert.Equal(Initial, added);
            Assert.Equal(Initial + Increment, updated);
            Assert.Equal(updated, _dictionary[Key]);
        }
    }
}
