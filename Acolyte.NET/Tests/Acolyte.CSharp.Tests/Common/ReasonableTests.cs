using System;
using Acolyte.Common;
using Xunit;

namespace Acolyte.Tests.Common;

public sealed class ReasonableTests
{
    private const string Reason = "Reason";

    public ReasonableTests()
    {
    }

    [Fact]
    public void Equals_SameReason_ComparesTheValues()
    {
        Assert.Equal(1.Because(Reason), 1.Because(Reason));
        Assert.NotEqual(1.Because(Reason), 2.Because(Reason));
        Assert.Equal(double.NaN.Because(Reason), double.NaN.Because(Reason));
        Assert.Equal("text".Because(Reason), new string("text".AsSpan()).Because(Reason));
        Assert.NotEqual("text".Because(Reason), ((string?) null).Because(Reason));
        Assert.Equal(((int?) null).Because(Reason), ((int?) null).Because(Reason));
        Assert.NotEqual(((int?) null).Because(Reason), ((int?) 0).Because(Reason));
    }

    [Fact]
    public void Equals_AnotherReason_ReturnsFalse()
    {
        Assert.NotEqual(1.Because(Reason), 1.Because("Another reason"));
    }

    [Fact]
    public void IsDefault_EachKindOfValue_ComparesWithTheDefaultOfTheType()
    {
        Assert.True(0.Because(Reason).IsDefault);
        Assert.False(1.Because(Reason).IsDefault);
        Assert.True(((string?) null).Because(Reason).IsDefault);
        Assert.False(string.Empty.Because(Reason).IsDefault);
        Assert.True(((int?) null).Because(Reason).IsDefault);
        Assert.False(((int?) 0).Because(Reason).IsDefault);
    }

    [Fact]
    public void Wrap_WithArguments_FormatsTheReason()
    {
        Assert.Equal("7 of 9", Reasonable.Wrap(1, "{0} of {1}", 7, 9).Reason);
        // Without arguments, the braces are ordinary text.
        Assert.Equal("{0}", Reasonable.Wrap(1, "{0}", Array.Empty<object>()).Reason);
    }
}
