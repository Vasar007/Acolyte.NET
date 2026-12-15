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
            const long first = (long) int.MaxValue + 1;
            var generator = new IncrementalKeyGenerator<int>(first);
            var keys = new long[200_000];

            // Act.
            await ConcurrentCalls.RunAsync(keys.Length, i => keys[i] = generator.GetKey(i));

            // Assert.
            Array.Sort(keys);
            for (int i = 0; i < keys.Length; ++i)
            {
                Assert.Equal(first + i, keys[i]);
            }
        }
    }
}
