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
        DiagnosticAnalyzer[] analyzers =
        [
            new StyleAnalyzer(),
            new TestAccessAnalyzer(),
            new DesignAnalyzer(),
            new ModelAnalyzer(),
            new EnvironmentAnalyzer(),
            new TestConventionAnalyzer(),
            new TestStructureAnalyzer(),
        ];

        var rules = analyzers.SelectMany(analyzer => analyzer.SupportedDiagnostics).ToArray();

        Assert.Distinct(rules.Select(rule => rule.Id));
        foreach (var rule in rules)
        {
            var expected = $"https://github.com/Vasar007/Acolyte.NET/blob/master/Docs/Rules/CSharp/{rule.Id}.md";
            Assert.Equal(expected, rule.HelpLinkUri);
        }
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
}
