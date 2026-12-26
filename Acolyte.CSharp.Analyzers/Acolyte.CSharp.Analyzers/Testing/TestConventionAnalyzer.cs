using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Acolyte.CSharp.Analyzers;

/// <summary>
/// Checks test class constructors, variable names and test data declarations.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class TestConventionAnalyzer : DiagnosticAnalyzer
{
    private const string Category = "Testing";
    private const string NUnitCaseSource = "NUnit.Framework.TestCaseSourceAttribute";

    private static readonly DiagnosticDescriptor Constructor = Rule.Create(
        "ACO3001",
        "Declare an explicit test class constructor",
        "Declare a {0} constructor for test class '{1}'",
        Category
    );

    private static readonly DiagnosticDescriptor VariableName = Rule.Create(
        "ACO3002",
        "Give test variables descriptive names",
        "Replace 'sut' with a name that describes the object's role",
        Category
    );

    private static readonly DiagnosticDescriptor TupleRow = Rule.Create(
        "ACO3003",
        "Use named types for test case rows",
        "Use a named type for test case parameter '{0}'",
        Category
    );

    private static readonly DiagnosticDescriptor CaseSource = Rule.Create(
        "ACO3004",
        "Use a separate type for NUnit test case sources",
        "Pass a separate source type to TestCaseSource using typeof",
        Category
    );

    /// <inheritdoc />
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(Constructor, VariableName, TupleRow, CaseSource);

    /// <inheritdoc />
    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSymbolAction(AnalyzeType, SymbolKind.NamedType);
    }

    private static void AnalyzeType(SymbolAnalysisContext context)
    {
        var type = (INamedTypeSymbol)context.Symbol;
        if (type.TypeKind != TypeKind.Class || type.IsImplicitlyDeclared)
        {
            return;
        }

        bool isTestClass = type.GetAttributes().Any(attribute => attribute.AttributeClass?.ToDisplayString() is
            "NUnit.Framework.TestFixtureAttribute" or
            "Microsoft.VisualStudio.TestTools.UnitTesting.TestClassAttribute");

        foreach (var member in type.GetMembers())
        {
            if (member is not IMethodSymbol { MethodKind: MethodKind.Ordinary } method)
            {
                continue;
            }

            var attributes = method.GetAttributes();
            if (!attributes.Any(IsTestAttribute))
            {
                continue;
            }

            isTestClass = true;
            AnalyzeTestParameters(context, method);
            AnalyzeCaseSources(context, type, attributes);
            AnalyzeVariableNames(context, method);
        }

        if (!isTestClass || type.IsStatic)
        {
            return;
        }

        var access = type.IsAbstract ? Accessibility.Protected : Accessibility.Public;
        if (!type.InstanceConstructors.Any(ctor => !ctor.IsImplicitlyDeclared && ctor.DeclaredAccessibility == access))
        {
            string modifier = type.IsAbstract ? "protected" : "public";
            context.ReportDiagnostic(Diagnostic.Create(Constructor, type.Locations[0], modifier, type.Name));
        }
    }

    private static bool IsTestAttribute(AttributeData attribute)
    {
        for (var type = attribute.AttributeClass; type != null; type = type.BaseType)
        {
            if (type.ToDisplayString() is "Xunit.FactAttribute" or "Xunit.TheoryAttribute" or
                "NUnit.Framework.TestAttribute" or "NUnit.Framework.TestCaseAttribute" or
                NUnitCaseSource or "NUnit.Framework.TheoryAttribute" or
                "Microsoft.VisualStudio.TestTools.UnitTesting.TestMethodAttribute")
            {
                return true;
            }
        }

        return false;
    }

    private static void AnalyzeTestParameters(SymbolAnalysisContext context, IMethodSymbol method)
    {
        foreach (var parameter in method.Parameters)
        {
            if (IsTuple(parameter.Type))
            {
                context.ReportDiagnostic(Diagnostic.Create(TupleRow, parameter.Locations[0], parameter.Name));
            }
        }
    }

    private static void AnalyzeCaseSources(
        SymbolAnalysisContext context,
        INamedTypeSymbol fixture,
        ImmutableArray<AttributeData> attributes)
    {
        foreach (var attribute in attributes)
        {
            if (attribute.AttributeClass?.ToDisplayString() != NUnitCaseSource ||
                attribute.ConstructorArguments.IsDefaultOrEmpty ||
                attribute.ApplicationSyntaxReference is not { } reference)
            {
                continue;
            }

            var source = attribute.ConstructorArguments[0];
            if (source.Kind != TypedConstantKind.Type || source.Value is not ITypeSymbol sourceType ||
                SymbolEqualityComparer.Default.Equals(sourceType, fixture))
            {
                var location = reference.GetSyntax(context.CancellationToken).GetLocation();
                context.ReportDiagnostic(Diagnostic.Create(CaseSource, location));
            }
        }
    }

    private static void AnalyzeVariableNames(SymbolAnalysisContext context, IMethodSymbol method)
    {
        foreach (var reference in method.DeclaringSyntaxReferences)
        {
            foreach (var node in reference.GetSyntax(context.CancellationToken).DescendantNodes())
            {
                var identifier = node switch
                {
                    VariableDeclaratorSyntax variable => variable.Identifier,
                    SingleVariableDesignationSyntax designation => designation.Identifier,
                    ForEachStatementSyntax loop => loop.Identifier,
                    CatchDeclarationSyntax exception => exception.Identifier,
                    ParameterSyntax parameter => parameter.Identifier,
                    _ => default,
                };

                if (identifier.ValueText == "sut")
                {
                    context.ReportDiagnostic(Diagnostic.Create(VariableName, identifier.GetLocation()));
                }
            }
        }
    }

    private static bool IsTuple(ITypeSymbol type)
    {
        if (type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable)
        {
            type = nullable.TypeArguments[0];
        }

        return type.IsTupleType ||
            (type is INamedTypeSymbol { Name: "Tuple" or "ValueTuple", Arity: > 0, ContainingType: null } &&
                type.ContainingNamespace.ToDisplayString() == "System");
    }
}
