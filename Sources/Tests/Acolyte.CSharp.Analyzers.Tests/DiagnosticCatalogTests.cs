using System;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis.Diagnostics;
using Xunit;

namespace Acolyte.CSharp.Analyzers.Tests;

public sealed class DiagnosticCatalogTests
{
    public DiagnosticCatalogTests()
    {
    }

    [Fact]
    public void SupportedDiagnostics_HaveUniqueIdsAndLinkToTheirCSharpArticles()
    {
        var rules = CreateAnalyzers().SelectMany(analyzer => analyzer.SupportedDiagnostics).ToArray();

        Assert.Distinct(rules.Select(rule => rule.Id));
        foreach (var rule in rules)
        {
            var expected = $"https://github.com/Vasar007/Acolyte.NET/blob/master/Docs/Rules/CSharp/{rule.Id}.md";
            Assert.Equal(expected, rule.HelpLinkUri);
        }
    }

    [Fact]
    public void ReleaseFiles_DescribeEachSupportedDiagnostic()
    {
        // The compiler cannot read the severity through the shared factory method.
        var rows = new[] { "Shipped", "Unshipped" }
            .SelectMany(name => File.ReadLines(Path.Combine(AppContext.BaseDirectory, $"AnalyzerReleases.{name}.md")))
            .Where(line => line.StartsWith("ACO", StringComparison.Ordinal))
            .Select(line => string.Join('|', line.Split('|').Take(3).Select(cell => cell.Trim())))
            // A later release can change the category or the severity of a rule.
            .GroupBy(row => row.Split('|')[0])
            .Select(changes => changes.Last());

        var rules = CreateAnalyzers().SelectMany(analyzer => analyzer.SupportedDiagnostics)
            .Select(rule => $"{rule.Id}|{rule.Category}|{(rule.IsEnabledByDefault ? rule.DefaultSeverity.ToString() : "Disabled")}");

        Assert.Equal(rules.Order(StringComparer.Ordinal), rows.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void TrailingCommaFix_HandlesTheTrailingCommaRule()
    {
        const string expectedId = "ACO1001";
        var fix = new TrailingCommaFix();
        var analyzer = new StyleAnalyzer();

        Assert.Equal(expectedId, Assert.Single(fix.FixableDiagnosticIds));
        Assert.Contains(analyzer.SupportedDiagnostics, rule => rule.Id == expectedId);
    }

    #region Helper Methods

    private static DiagnosticAnalyzer[] CreateAnalyzers()
    {
        return
        [
            new StyleAnalyzer(),
            new TestAccessAnalyzer(),
            new DesignAnalyzer(),
            new ModelAnalyzer(),
            new EnvironmentAnalyzer(),
            new TestConventionAnalyzer(),
            new TestStructureAnalyzer(),
        ];
    }

    #endregion
}
