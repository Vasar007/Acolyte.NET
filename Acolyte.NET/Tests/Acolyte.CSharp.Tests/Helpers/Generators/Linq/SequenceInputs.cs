using System;
using System.Collections.Generic;
using System.Linq;
using Acolyte.Tests.Creators;
using Acolyte.Tests.Mocked;

namespace Acolyte.Tests.Helpers.Generators.Linq
{
    internal static class SequenceInputs
    {
        public static IReadOnlyList<int> UniqueKeys(int count)
        {
            // Duplicate join keys can multiply the output. See https://github.com/dotnet/runtime/issues/55219
            return Enumerable.Range(0, count).ToList().AsReadOnly();
        }

        public static MockEqualityComparer<long> KeyComparer(int keyCount)
        {
            var keys = UniqueKeys(keyCount).Select(key => (long) key);
            return MockEqualityComparer.SetupDefaultFor(keys);
        }

        public static IReadOnlyList<int> MixedValues()
        {
            const int seed = 127;
            return TestDataCreator.CreateRandomInt32List(new Random(seed));
        }
    }
}
