using System.Collections.Immutable;
using System.Linq;
using Acolyte.Common.Analyzers;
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
    /// <inheritdoc />
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(Rule.TestConstructor, Rule.TestVariable, Rule.TupleRow, Rule.CaseSource);

    /// <inheritdoc />
    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSymbolAction(AnalyzeType, SymbolKind.NamedType);
    }

    private static void AnalyzeType(SymbolAnalysisContext context)
    {
        var type = (INamedTypeSymbol) context.Symbol;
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
            context.ReportDiagnostic(Diagnostic.Create(Rule.TestConstructor, type.Locations[0], modifier, type.Name));
        }
    }

    internal static bool IsTestAttribute(AttributeData attribute)
    {
        for (var type = attribute.AttributeClass; type != null; type = type.BaseType)
        {
            if (RulePolicy.IsTestAttribute(type.ToDisplayString()))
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
                context.ReportDiagnostic(Diagnostic.Create(Rule.TupleRow, parameter.Locations[0], parameter.Name));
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
            if (attribute.AttributeClass?.ToDisplayString() != RulePolicy.NUnitCaseSource ||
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
                context.ReportDiagnostic(Diagnostic.Create(Rule.CaseSource, location));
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

                if (RulePolicy.IsTestVariable(identifier.ValueText))
                {
                    context.ReportDiagnostic(Diagnostic.Create(Rule.TestVariable, identifier.GetLocation()));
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
