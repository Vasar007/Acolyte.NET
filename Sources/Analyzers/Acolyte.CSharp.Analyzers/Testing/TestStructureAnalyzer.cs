using System;
using System.Collections.Immutable;
using System.Linq;
using Acolyte.Common.Analyzers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Acolyte.CSharp.Analyzers;

/// <summary>
/// Checks test layout and setup only on classes with recognized test attributes.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class TestStructureAnalyzer : DiagnosticAnalyzer
{
    private const string Fixture = "NUnit.Framework.TestFixtureAttribute";
    private const string FixtureSource = "NUnit.Framework.TestFixtureSourceAttribute";

    /// <inheritdoc />
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(
            Rule.TestSections,
            Rule.TestName,
            Rule.FixturePolicy,
            Rule.DirectMock,
            Rule.AsyncWrapper,
            Rule.TestFactory,
            Rule.HelperOrder,
            Rule.HelperOverload
        );

    /// <inheritdoc />
    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSymbolStartAction(StartType, SymbolKind.NamedType);
    }

    private static void StartType(SymbolStartAnalysisContext context)
    {
        var type = (INamedTypeSymbol) context.Symbol;
        if (type.TypeKind != TypeKind.Class || type.IsImplicitlyDeclared)
        {
            return;
        }

        var attributes = type.GetAttributes().Select(a => a.AttributeClass?.ToDisplayString()).ToArray();
        var tests = type.GetMembers().OfType<IMethodSymbol>()
            .Where(m => m.GetAttributes().Any(TestConventionAnalyzer.IsTestAttribute))
            .ToImmutableHashSet<IMethodSymbol>(SymbolEqualityComparer.Default);
        bool hasFixture = attributes.Contains(Fixture);
        bool nunit = hasFixture || attributes.Contains(FixtureSource) ||
            tests.Any(m => m.GetAttributes().Any(IsNUnitTest));
        if (!nunit && tests.Count == 0 &&
            !attributes.Contains("Microsoft.VisualStudio.TestTools.UnitTesting.TestClassAttribute"))
        {
            return;
        }

        context.RegisterOperationAction(c => CheckMock(c, type), OperationKind.Invocation);
        context.RegisterOperationAction(c => CheckLambda(c, tests), OperationKind.AnonymousFunction);
        context.RegisterSymbolEndAction(c =>
        {
            if (nunit && !type.IsAbstract && (!hasFixture || attributes.Count(a => a is
                "NUnit.Framework.ParallelizableAttribute" or "NUnit.Framework.NonParallelizableAttribute") != 1))
            {
                c.ReportDiagnostic(Diagnostic.Create(Rule.FixturePolicy, type.Locations[0], type.Name));
            }

            foreach (var test in tests)
            {
                foreach (var reference in test.DeclaringSyntaxReferences)
                {
                    if (reference.GetSyntax(c.CancellationToken) is MethodDeclarationSyntax method)
                    {
                        CheckMethod(c, method);
                    }
                }
            }

            CheckHelpers(c, type);
        });
    }

    private static bool IsNUnitTest(AttributeData attribute)
    {
        for (var type = attribute.AttributeClass; type != null; type = type.BaseType)
        {
            if (type.ToDisplayString() is "NUnit.Framework.TestAttribute" or "NUnit.Framework.TestCaseAttribute"
                or RulePolicy.NUnitCaseSource or "NUnit.Framework.TheoryAttribute")
            {
                return true;
            }
        }

        return false;
    }

    private static void CheckMethod(SymbolAnalysisContext context, MethodDeclarationSyntax method)
    {
        string name = method.Identifier.ValueText;
        var parts = name.Split('_');
        if (parts.Length != 3 || parts.Any(string.IsNullOrEmpty))
        {
            context.ReportDiagnostic(Diagnostic.Create(Rule.TestName, method.Identifier.GetLocation(), name));
        }

        if (method.Body is { Statements.Count: > 0 } body && !HasSections(body))
        {
            context.ReportDiagnostic(Diagnostic.Create(Rule.TestSections, method.Identifier.GetLocation(), name));
        }
    }

    private static bool HasSections(BlockSyntax body)
    {
        int step = 0;
        var text = body.SyntaxTree.GetText();
        foreach (var statement in body.Statements)
        {
            foreach (var trivia in statement.GetLeadingTrivia())
            {
                if (!trivia.IsKind(SyntaxKind.SingleLineCommentTrivia))
                {
                    continue;
                }

                string heading = trivia.ToString().TrimEnd();
                int next = (step, heading) switch
                {
                    (0, "// Arrange.") => 1,
                    (0, "// Arrange & Act.") => 2,
                    (0, "// Arrange, Act & Assert.") => 3,
                    (1, "// Act.") => 2,
                    (1, "// Act & Assert.") => 3,
                    (2, "// Assert.") => 3,
                    _ => -1,
                };
                if (next == -1)
                {
                    if (heading is "// Arrange." or "// Act." or "// Assert." or "// Act & Assert."
                        or "// Arrange & Act." or "// Arrange, Act & Assert.")
                    {
                        return false;
                    }

                    continue;
                }

                int line = text.Lines.GetLineFromPosition(trivia.SpanStart).LineNumber;
                if (line + 1 >= text.Lines.Count || !string.IsNullOrWhiteSpace(text.Lines[line + 1].ToString()))
                {
                    return false;
                }

                step = next;
            }
        }

        return step == 3;
    }

    private static void CheckMock(OperationAnalysisContext context, INamedTypeSymbol type)
    {
        var call = (IInvocationOperation) context.Operation;
        var method = call.TargetMethod.ReducedFrom ?? call.TargetMethod;
        if (!SymbolEqualityComparer.Default.Equals(type, context.ContainingSymbol.ContainingType) ||
            call.TargetMethod.TypeArguments.FirstOrDefault() is not INamedTypeSymbol { TypeKind: TypeKind.Interface } contract)
        {
            return;
        }

        if ((method.Name == "For" && method.ContainingType.ToDisplayString() == "NSubstitute.Substitute") ||
            (method.Name is "Create" or "Freeze" && !IsCollectionData(contract) &&
                method.ContainingType.ToDisplayString() is "AutoFixture.SpecimenFactory" or "AutoFixture.FixtureFreezer"))
        {
            context.ReportDiagnostic(Diagnostic.Create(Rule.DirectMock, call.Syntax.GetLocation(), type.Name));
        }
    }

    private static bool IsCollectionData(INamedTypeSymbol contract)
    {
        return contract.ContainingNamespace.ToDisplayString() == "System.Collections.Generic" &&
            contract.MetadataName is "IEnumerable`1" or "ICollection`1" or "IList`1" or "ISet`1" or
                "IReadOnlyCollection`1" or "IReadOnlyList`1" or "IDictionary`2" or "IReadOnlyDictionary`2";
    }

    private static void CheckLambda(OperationAnalysisContext context, ImmutableHashSet<IMethodSymbol> tests)
    {
        if (context.ContainingSymbol is not IMethodSymbol test || !tests.Contains(test) ||
            context.Operation.Syntax is not ParenthesizedLambdaExpressionSyntax
            {
                AsyncKeyword.RawKind: (int) SyntaxKind.AsyncKeyword,
                ParameterList.Parameters.Count: 0,
                Body: AwaitExpressionSyntax { Expression: InvocationExpressionSyntax invocation },
            } lambda ||
            invocation.DescendantNodes(n => n is not AnonymousFunctionExpressionSyntax).OfType<AwaitExpressionSyntax>().Any())
        {
            return;
        }

        var model = context.Operation.SemanticModel!;
        var result = model.GetTypeInfo(invocation, context.CancellationToken).Type;
        var function = (IAnonymousFunctionOperation) context.Operation;
        if (result is INamedTypeSymbol named && named.OriginalDefinition.ToDisplayString() is
            "System.Threading.Tasks.Task" or "System.Threading.Tasks.Task<TResult>" &&
            (SymbolEqualityComparer.Default.Equals(result, function.Symbol.ReturnType) ||
                function.Symbol.ReturnType.ToDisplayString() == "System.Threading.Tasks.Task"))
        {
            context.ReportDiagnostic(Diagnostic.Create(Rule.AsyncWrapper, lambda.GetLocation(), test.Name));
        }
    }

    private static void CheckHelpers(SymbolAnalysisContext context, INamedTypeSymbol type)
    {
        var helpers = type.GetMembers().OfType<IMethodSymbol>()
            .Where(m => m.MethodKind == MethodKind.Ordinary &&
                m.DeclaredAccessibility == Accessibility.Private &&
                !m.IsImplicitlyDeclared && m.GetAttributes().IsEmpty)
            .ToArray();
        if (helpers.Length == 0)
        {
            return;
        }

        var overloads = helpers.GroupBy(m => m.Name).Where(g => g.Count() > 1)
            .Select(g => g.Key).ToImmutableHashSet();
        foreach (var reference in type.DeclaringSyntaxReferences)
        {
            if (reference.GetSyntax(context.CancellationToken) is not TypeDeclarationSyntax declaration)
            {
                continue;
            }

            var methods = declaration.Members.OfType<MethodDeclarationSyntax>()
                .Where(m => helpers.Any(h => h.Locations.Any(l => l.SourceTree == m.SyntaxTree &&
                    l.SourceSpan == m.Identifier.Span))).ToArray();
            if (methods.Length == 0)
            {
                continue;
            }

            if (!HasHelperRegion(declaration, methods))
            {
                context.ReportDiagnostic(Diagnostic.Create(Rule.HelperOrder, methods[0].Identifier.GetLocation(), type.Name));
            }

            foreach (var method in methods)
            {
                string name = method.Identifier.ValueText;
                bool create = name.StartsWith("Create", StringComparison.Ordinal);
                if (create && name.EndsWith("WithAllArguments", StringComparison.Ordinal))
                {
                    if (overloads.Contains(name) || method.ParameterList.Parameters.Any(p => p.Default != null) ||
                        method.DescendantNodes().Any(n => n.IsKind(SyntaxKind.CoalesceExpression) ||
                            n.IsKind(SyntaxKind.CoalesceAssignmentExpression)))
                    {
                        context.ReportDiagnostic(Diagnostic.Create(Rule.TestFactory, method.Identifier.GetLocation(), name));
                    }
                }
                else if (overloads.Contains(name) && (create || name.StartsWith("Generate", StringComparison.Ordinal)))
                {
                    context.ReportDiagnostic(Diagnostic.Create(Rule.HelperOverload, method.Identifier.GetLocation(), name));
                }
            }
        }
    }

    /// <summary>
    /// Accepts protected methods and private methods with an attribute beside the helpers.
    /// </summary>
    private static bool IsOptionalHelper(MemberDeclarationSyntax member)
    {
        return member is MethodDeclarationSyntax { ExplicitInterfaceSpecifier: null } method &&
            (method.AttributeLists.Any()
                ? !method.Modifiers.Any(m => m.IsKind(SyntaxKind.PublicKeyword) || m.IsKind(SyntaxKind.InternalKeyword) ||
                    m.IsKind(SyntaxKind.ProtectedKeyword))
                : method.Modifiers.Any(SyntaxKind.ProtectedKeyword));
    }

    private static bool HasHelperRegion(TypeDeclarationSyntax type, MethodDeclarationSyntax[] methods)
    {
        var first = type.Members.IndexOf(methods[0]);
        while (first > 0 && IsOptionalHelper(type.Members[first - 1]))
        {
            first--;
        }

        var tail = type.Members.Skip(first).ToArray();
        if (tail.Any(m => !methods.Contains(m) && !IsOptionalHelper(m)))
        {
            return false;
        }

        var regions = tail.TakeWhile(m => m.SpanStart <= methods[0].SpanStart)
            .SelectMany(m => m.GetLeadingTrivia())
            .Where(t => t.IsKind(SyntaxKind.RegionDirectiveTrivia))
            .Select(t => (RegionDirectiveTriviaSyntax) t.GetStructure()!)
            .Where(r => r.ToString().TrimEnd() == "#region Helper Methods").ToArray();
        if (regions.Length != 1)
        {
            return false;
        }

        var end = regions[0].GetRelatedDirectives().Last();
        return end.IsKind(SyntaxKind.EndRegionDirectiveTrivia) &&
            end.SpanStart >= tail[tail.Length - 1].Span.End && end.SpanStart < type.CloseBraceToken.SpanStart;
    }
}
