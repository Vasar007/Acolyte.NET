using System;
using System.IO;
using System.Threading.Tasks;
using System.Xml.Linq;
using Acolyte.Basic.Disposal;
using Acolyte.Numeric;
using Acolyte.Xml;

namespace Acolyte.PackageClient;

/// <summary>
/// Calls that compile with the last release. A new overload, interface or annotation can break them.
/// </summary>
internal static class Compatibility
{
    // Method groups fail after a new overload with the same type parameters.
    public static Func<XElement, double> ReadElement { get; } = XDocumentParser.GetElementValue<double>;

    public static Func<XElement, string, int> ReadAttribute { get; } = XDocumentParser.GetAttributeValue<int>;

    public static Action<Lazy<StringReader?>?> DisposeReader { get; } = DisposableExtensions.DisposeSafe<StringReader>;

    public static void DisposeExplicitly(Lazy<StringReader?>? reader)
    {
        reader.DisposeSafe<StringReader>();
    }

    public static ValueTask DisposeAsync(IAsyncDisposable resource)
    {
#pragma warning disable CS0618 // The replacement does not exist in the last release.
        return resource.DisposeSafe();
#pragma warning restore CS0618
    }

    // A new interface of DataSize can make its branch unreachable.
    public static object GetSortKey(object item)
    {
        return item switch
        {
            IComparable scalar => scalar,
            DataSize size => size.Bytes,
            _ => string.Empty
        };
    }
}
