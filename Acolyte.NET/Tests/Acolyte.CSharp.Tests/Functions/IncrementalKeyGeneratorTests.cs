using System;
using System.Threading.Tasks;
using Acolyte.Functions;
using Acolyte.Tests.Threading;
using Xunit;

namespace Acolyte.Tests.Functions
{
    public sealed class IncrementalKeyGeneratorTests
    {
        public IncrementalKeyGeneratorTests()
        {
        }

        [Fact]
        public async Task GetKey_ConcurrentCalls_ReturnEachKeyOnce()
        {
            // Arrange.
            const long firstKey = (long) int.MaxValue + 1;
            var generator = new IncrementalKeyGenerator<int>(firstKey);
            var keys = new long[ConcurrentCalls.CallCount];

            // Act.
            await ConcurrentCalls.RunAsync(keys.Length, i => keys[i] = generator.GetKey(i));

            // Assert.
            Array.Sort(keys);
            for (int i = 0; i < keys.Length; ++i)
            {
                Assert.Equal(firstKey + i, keys[i]);
            }
        }
    }
}
