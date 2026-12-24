using System;
using System.Globalization;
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

    [Theory]
    [InlineData("en-US")]
    [InlineData("de-DE")]
    public void GetValue_Number_DoesNotDependOnTheCulture(string culture)
    {
        // Arrange.
        var item = new XElement("item", new XAttribute("price", "1.5"), "-1.5E2");
        var parser = new XDocumentParser(new XDocument(new XElement("root", item)));
        var previous = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);

        try
        {
            // Act & Assert.
            Assert.Equal(1.5, XDocumentParser.GetAttributeValue<double>(item, "price"));
            Assert.Equal(1.5f, XDocumentParser.GetAttributeValue<float>(item, "price"));
            Assert.Equal(1.5m, parser.GetAttributeValue<decimal>("item", "price"));
            Assert.Equal(-150, XDocumentParser.GetElementValue<double>(item));
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    [Fact]
    public void GetElementValue_LocalizedNumber_IsRejected()
    {
        var item = new XElement("item", "1,5");

        Assert.Throws<FormatException>(() => XDocumentParser.GetElementValue<double>(item));
        Assert.Throws<FormatException>(() => XDocumentParser.GetElementValue<float>(item));
        Assert.Throws<FormatException>(() => XDocumentParser.GetElementValue<decimal>(item));
    }

    [Fact]
    public void GetElementValue_OtherTypes_UseTheInvariantFormat()
    {
        Assert.True(XDocumentParser.GetElementValue<bool>(new XElement("item", "True")));
        Assert.Equal(-7, XDocumentParser.GetElementValue<int>(new XElement("item", "-7")));
        Assert.Equal(
            new DateTime(2026, 3, 4), XDocumentParser.GetElementValue<DateTime>(new XElement("item", "03/04/2026"))
        );
    }
}
