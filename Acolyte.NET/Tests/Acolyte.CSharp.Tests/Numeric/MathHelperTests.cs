using System;
using Acolyte.Numeric;
using Xunit;

namespace Acolyte.Tests.Numeric;

public sealed class MathHelperTests
{
    public MathHelperTests()
    {
    }

    [Fact]
    public void NumberOfDigits_NegativeValue_ReportsTheValue()
    {
        var error = Assert.Throws<NotImplementedException>(() => MathHelper.NumberOfDigits(-5));

        Assert.Contains($"'{-5}'", error.Message);
    }
}
