using System;
using System.Xml.Linq;
using Acolyte.Xml;
using Xunit;

namespace Acolyte.Tests.Xml;

public sealed class XDocumentParserTests
{
    public XDocumentParserTests()
    {
    }

    [Fact]
    public void Constructor_WithoutRoot_ShouldReportTheDocument()
    {
        var document = new XDocument();

        Assert.Throws<ArgumentNullException>("document", () => new XDocumentParser(document));
    }

    [Fact]
    public void FindSubelement_WithEmptyName_ShouldReportTheParameter()
    {
        var parent = new XElement("root");

        Assert.Throws<ArgumentException>("subelement", () => XDocumentParser.FindSubelement(parent, string.Empty));
    }
}
