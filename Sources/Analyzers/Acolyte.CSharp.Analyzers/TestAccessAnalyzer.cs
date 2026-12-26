using System.Collections.Immutable;
using Acolyte.Common.Analyzers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Acolyte.CSharp.Analyzers;

/// <summary>
/// Reports grants to test assemblies, including attributes emitted by the SDK.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class TestAccessAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Access = Rule.Create(
        RulePolicy.TestAssemblyId,
        "Keep implementation details private",
        "Review internal access for test assembly '{0}' and prefer testing the public contract",
        "Design",
        enabled: true,
        customTags: [WellKnownDiagnosticTags.CompilationEnd]
    );

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(Access);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.EnableConcurrentExecution();
        context.RegisterCompilationAction(Analyze);
    }

    private static void Analyze(CompilationAnalysisContext context)
    {
        var attributeType = context.Compilation.GetTypeByMetadataName("System.Runtime.CompilerServices.InternalsVisibleToAttribute");
        if (attributeType is null)
        {
            return;
        }

        var options = context.Options.AnalyzerConfigOptionsProvider.GlobalOptions;
        options.TryGetValue("acolyte_test_assemblies", out string? configured);
        foreach (var attribute in context.Compilation.Assembly.GetAttributes())
        {
            if (!SymbolEqualityComparer.Default.Equals(attribute.AttributeClass, attributeType) ||
                attribute.ConstructorArguments.Length != 1 ||
                attribute.ConstructorArguments[0].Value is not string identity)
            {
                continue;
            }

            string name = identity.Split(',')[0].Trim();
            if (!RulePolicy.IsTestAssembly(name, configured))
            {
                continue;
            }

            var location = attribute.ApplicationSyntaxReference?.GetSyntax(context.CancellationToken).GetLocation();
            context.ReportDiagnostic(Diagnostic.Create(Access, location, name));
        }
    }
}
