using System;
using System.Collections.Generic;
using Acolyte.Xml;
using Xunit;

namespace Acolyte.Tests.Xml;

public sealed class XmlHelperTests
{
    public XmlHelperTests()
    {
    }

    [Theory]
    [InlineData("")]
    [InlineData("a < b & \"c\"")]
    [InlineData("\u0416 \U0001F600")]
    public void Serialize_Text_RoundTrips(string text)
    {
        var source = new List<string?> { text, null };

        string xml = XmlHelper.SerializeToStringXml(source);

        Assert.Equal(source, XmlHelper.DeserializeFromStringXml<List<string?>>(xml));
    }

    [Fact]
    public void Serialize_NullReference_RoundTrips()
    {
        string xml = XmlHelper.SerializeToStringXml<string>(null);

        Assert.Null(XmlHelper.DeserializeFromStringXml<string>(xml));
    }

    [Fact]
    public void Deserialize_InvalidText_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => XmlHelper.DeserializeFromStringXml<int>(null!));
        Assert.Throws<InvalidOperationException>(() => XmlHelper.DeserializeFromStringXml<int>("<int>1"));
    }
}
