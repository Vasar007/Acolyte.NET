using Microsoft.CodeAnalysis;

namespace Acolyte.CSharp.Analyzers;

internal static class Rule
{
    internal static DiagnosticDescriptor Create(
        string id,
        string title,
        string message,
        string category,
        bool enabled = false,
        params string[] customTags)
    {
        return new DiagnosticDescriptor(
            id,
            title,
            message,
            category,
            DiagnosticSeverity.Info,
            enabled,
            helpLinkUri: $"https://github.com/Vasar007/Acolyte.NET/blob/master/Docs/Rules/{id}.md",
            customTags: customTags
        );
    }
}
