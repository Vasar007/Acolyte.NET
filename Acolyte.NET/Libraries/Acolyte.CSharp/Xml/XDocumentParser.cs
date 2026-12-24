using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using System.Xml.Linq;
using Acolyte.Assertions;

namespace Acolyte.Xml;

/// <summary>
/// Represents a XML document parser.
/// </summary>
public sealed class XDocumentParser
{
    /// <summary>
    /// Keeps passed document inside instance.
    /// </summary>
    private readonly XDocument _document;


    /// <summary>
    /// Creates XML parser with specified document object to process.
    /// </summary>
    /// <param name="document">XML document to parse.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="document" /> or it property <c>Root</c> is <see langword="null" />.
    /// </exception>
    public XDocumentParser(XDocument document)
    {
        document.ThrowIfNull();
        document.Root.ThrowIfNull(nameof(document));

        _document = document;
    }

    /// <summary>
    /// Gets attribute value in passed element.
    /// </summary>
    /// <param name="element">Element to process.</param>
    /// <param name="attribute">Name of the attribute.</param>
    /// <returns>string value if found attribute; otherwise, empty string.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="element" /> is <see langword="null" />. -or-
    /// <paramref name="attribute" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="attribute" /> presents empty string.
    /// </exception>
    public static string GetAttributeValue(XElement element, string attribute)
    {
        element.ThrowIfNull();
        attribute.ThrowIfNullOrEmpty();

        string? value = element.Attribute(attribute)?.Value;
        return value ?? string.Empty;
    }

    /// <summary>
    /// Gets attribute in passed element and converts to specified type.
    /// </summary>
    /// <remarks>
    /// <see cref="float" />, <see cref="double" /> and <see cref="decimal" /> use the number format of the XML standard.
    /// Other types use the invariant culture. For a localized value, parse the text of the overload that returns a string.
    /// </remarks>
    /// <typeparam name="T">Type to convert.</typeparam>
    /// <param name="element">Element to process.</param>
    /// <param name="attribute">Name of the attribute.</param>
    /// <returns>
    /// Converted value if found attribute; otherwise, exception could be thrown.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="element" /> is <see langword="null" />. -or-
    /// <paramref name="attribute" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="attribute" /> presents empty string.
    /// </exception>
    public static T GetAttributeValue<T>(XElement element, string attribute)
        where T : IConvertible
    {
        string stringValue = GetAttributeValue(element, attribute);
        return ConvertValue<T>(stringValue);
    }

    /// <summary>
    /// Gets element value.
    /// </summary>
    /// <param name="element">Element to process.</param>
    /// <returns>string value if element is valid; otherwise, empty string.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="element" /> is <see langword="null" />.
    /// </exception>
    public static string GetElementValue(XElement element)
    {
        element.ThrowIfNull();

        string value = element.Value;
        return value ?? string.Empty;
    }

    /// <summary>
    /// Gets element value and converts to specified type.
    /// </summary>
    /// <remarks>
    /// <see cref="float" />, <see cref="double" /> and <see cref="decimal" /> use the number format of the XML standard.
    /// Other types use the invariant culture. For a localized value, parse the text of the overload that returns a string.
    /// </remarks>
    /// <typeparam name="T">Type to convert.</typeparam>
    /// <param name="element">Element to process.</param>
    /// <returns>
    /// Converted value if element is valid; otherwise, exception could be thrown.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="element" /> is <see langword="null" />.
    /// </exception>
    public static T GetElementValue<T>(XElement element)
        where T : IConvertible
    {
        string stringValue = GetElementValue(element);
        return ConvertValue<T>(stringValue);
    }

    /// <summary>
    /// Finds subelement (child element) in specified element.
    /// </summary>
    /// <param name="element">Element to process.</param>
    /// <param name="subelement">Name of the subelement to find.</param>
    /// <returns>First found subelement which can be <see langword="null" />.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="element" /> is <see langword="null" />. -or-
    /// <paramref name="subelement" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="subelement" /> presents empty string.
    /// </exception>
    public static XElement? FindSubelement(XElement element, string subelement)
    {
        element.ThrowIfNull();
        subelement.ThrowIfNullOrEmpty();

        return element.Element(subelement);
    }

    /// <summary>
    /// Finds subelements (child elements) in specified element.
    /// </summary>
    /// <param name="element">Element to process.</param>
    /// <returns>Returns collection of the child elements of passed element.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="element" /> is <see langword="null" />.
    /// </exception>
    public static IEnumerable<XElement> FindSubelements(XElement element)
    {
        element.ThrowIfNull();

        return element.Elements();
    }

    /// <summary>
    /// Finds element in XML document and gets attribute value.
    /// </summary>
    /// <param name="element">Name of the element to find.</param>
    /// <param name="attribute">Name of the attribute.</param>
    /// <returns>string value if found attribute; otherwise, empty string.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="element" /> is <see langword="null" />. -or-
    /// <paramref name="attribute" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="element" /> or <paramref name="attribute" /> presents empty string.
    /// </exception>
    public string GetAttributeValue(string element, string attribute)
    {
        element.ThrowIfNullOrEmpty();
        attribute.ThrowIfNullOrEmpty();

        string? value = _document.Root?.Element(element)?.Attribute(attribute)?.Value;
        return value ?? string.Empty;
    }

    /// <summary>
    /// Finds element in XML document, gets attribute value and converts to specified type.
    /// </summary>
    /// <remarks>
    /// <see cref="float" />, <see cref="double" /> and <see cref="decimal" /> use the number format of the XML standard.
    /// Other types use the invariant culture. For a localized value, parse the text of the overload that returns a string.
    /// </remarks>
    /// <typeparam name="T">Type to convert.</typeparam>
    /// <param name="element">Name of the element to find.</param>
    /// <param name="attribute">Name of the attribute.</param>
    /// <returns>
    /// Converted value if found attribute; otherwise, exception could be thrown.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="element" /> is <see langword="null" />. -or-
    /// <paramref name="attribute" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="element" /> or <paramref name="attribute" /> presents empty string.
    /// </exception>
    public T GetAttributeValue<T>(string element, string attribute)
        where T : IConvertible
    {
        string stringValue = GetAttributeValue(element, attribute);
        return ConvertValue<T>(stringValue);
    }

    /// <summary>
    /// Finds element in XML document.
    /// </summary>
    /// <param name="element">Name of the element to find.</param>
    /// <returns>First found element which can be <see langword="null" />.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="element" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="element" /> presents empty string.
    /// </exception>
    public XElement? FindElement(string element)
    {
        element.ThrowIfNullOrEmpty();

        return _document.Root?.Element(element);
    }

    private static T ConvertValue<T>(string value)
        where T : IConvertible
    {
        // The number styles of Convert accept a group separator, so 1,5 becomes 15.
        object result = Type.GetTypeCode(typeof(T)) switch
        {
            TypeCode.Single => XmlConvert.ToSingle(value),
            TypeCode.Double => XmlConvert.ToDouble(value),
            TypeCode.Decimal => XmlConvert.ToDecimal(value),
            _ => Convert.ChangeType(value, typeof(T), CultureInfo.InvariantCulture)
        };

        return (T) result;
    }
}
