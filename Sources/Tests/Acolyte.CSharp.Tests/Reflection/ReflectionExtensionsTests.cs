using System.Collections.Generic;
using System.Linq;
using Acolyte.Reflection;
using Xunit;

namespace Acolyte.Tests.Reflection;

public sealed class ReflectionExtensionsTests
{
    public ReflectionExtensionsTests()
    {
    }

    [Fact]
    public void EnumeratePublicInstanceProperties_TypeWithAnIndexer_SkipsTheIndexer()
    {
        var values = new List<int>(capacity: 8) { 1, 2 };

        Assert.Equal(new object[] { 2, 8 }.Order(), values.EnumeratePublicInstanceProperties().Order());
    }
}
