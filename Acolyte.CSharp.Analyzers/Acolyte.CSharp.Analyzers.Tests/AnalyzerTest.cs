using System;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Xunit;

namespace Acolyte.CSharp.Analyzers.Tests;

internal static class AnalyzerTest
{
    internal static readonly ImmutableArray<MetadataReference> References =
        ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
            .Split(Path.PathSeparator)
            .Select(path => (MetadataReference)MetadataReference.CreateFromFile(path))
            .ToImmutableArray();

    internal static async Task<ImmutableArray<Diagnostic>> RunAsync(
        string source, params DiagnosticAnalyzer[] analyzers)
    {
        return await RunAsync([source], OutputKind.DynamicallyLinkedLibrary, analyzers);
    }

    internal static async Task<ImmutableArray<Diagnostic>> RunAsync(
        string[] sources, OutputKind kind, params DiagnosticAnalyzer[] analyzers)
    {
        var trees = sources.Select((source, i) => CSharpSyntaxTree.ParseText(
            source,
            new CSharpParseOptions(LanguageVersion.CSharp12),
            i == 0 ? "Sample.cs" : $"Generated{i}.g.cs"
        ));
        var options = new CSharpCompilationOptions(kind)
            .WithSpecificDiagnosticOptions(analyzers.SelectMany(a => a.SupportedDiagnostics)
                .ToImmutableDictionary(d => d.Id, _ => ReportDiagnostic.Info));
        var compilation = CSharpCompilation.Create("Example", trees, References, options);
        Assert.Empty(compilation.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error));
        var result = await compilation.WithAnalyzers([..analyzers]).GetAnalyzerDiagnosticsAsync();
        Assert.DoesNotContain(result, d => d.Id == "AD0001");
        return result.OrderBy(d => d.Location.SourceSpan.Start).ThenBy(d => d.Id).ToImmutableArray();
    }
}
