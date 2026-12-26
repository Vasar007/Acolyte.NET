using System;
using System.Collections.Concurrent;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Acolyte.CSharp.Analyzers;

/// <summary>
/// Checks C# type declarations, method signatures and hash code implementations.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class DesignAnalyzer : DiagnosticAnalyzer
{
    private const string Category = "Design";

    private static readonly DiagnosticDescriptor UseHashCode = Rule.Create(
        "ACO2001",
        "Use System.HashCode in GetHashCode",
        "Use HashCode.Combine or HashCode.Add and ToHashCode without XOR",
        Category
    );

    private static readonly DiagnosticDescriptor SealClass = Rule.Create(
        "ACO2002",
        "Seal classes without extension points",
        "Consider sealing '{0}' if callers do not need to derive from it",
        Category,
        customTags: [WellKnownDiagnosticTags.CompilationEnd]
    );

    private static readonly DiagnosticDescriptor AvoidNestedType = Rule.Create(
        "ACO2003",
        "Avoid nested types",
        "Move '{0}' to namespace scope",
        Category
    );

    private static readonly DiagnosticDescriptor AvoidOptionalParameter = Rule.Create(
        "ACO2004",
        "Prefer overloads to optional parameters",
        "Require '{0}' or provide an overload that supplies its value",
        Category
    );

    private static readonly DiagnosticDescriptor UseUri = Rule.Create(
        "ACO2005",
        "Use Uri for public link properties",
        "Consider using Uri for the link property '{0}'",
        Category
    );

    private static readonly DiagnosticDescriptor TupleReturn = Rule.Create(
        "ACO2007",
        "Use a named result type",
        "Consider returning a named record from '{0}' instead of a tuple",
        Category
    );

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(UseHashCode, SealClass, AvoidNestedType, AvoidOptionalParameter, UseUri, TupleReturn);

    /// <inheritdoc />
    public override void Initialize(AnalysisContext context)
    {
        // Generated subclasses can require a handwritten base to stay open.
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze);
        context.EnableConcurrentExecution();

        context.RegisterCompilationStartAction(start =>
        {
            var candidates = new ConcurrentDictionary<INamedTypeSymbol, bool>(SymbolEqualityComparer.Default);
            start.RegisterSymbolAction(ctx => AnalyzeType(ctx, candidates), SymbolKind.NamedType);
            start.RegisterCompilationEndAction(end =>
            {
                foreach (var entry in candidates)
                {
                    if (entry.Value)
                    {
                        var type = entry.Key;
                        end.ReportDiagnostic(Diagnostic.Create(SealClass, type.Locations[0], type.Name));
                    }
                }
            });
        });
        context.RegisterSymbolAction(AnalyzeProperty, SymbolKind.Property);
        context.RegisterSymbolAction(AnalyzeReturn, SymbolKind.Method);
        context.RegisterSyntaxNodeAction(AnalyzeParameter, SyntaxKind.Parameter);
        context.RegisterSyntaxNodeAction(AnalyzeHashCode, SyntaxKind.MethodDeclaration);
    }

    private static void AnalyzeType(SymbolAnalysisContext context, ConcurrentDictionary<INamedTypeSymbol, bool> candidates)
    {
        var type = (INamedTypeSymbol)context.Symbol;
        if (type.IsImplicitlyDeclared || type.Name.Length == 0)
        {
            return;
        }

        if (type.ContainingType is not null)
        {
            context.ReportDiagnostic(Diagnostic.Create(AvoidNestedType, type.Locations[0], type.Name));
        }

        // A derived type and its base can arrive in either order.
        if (type.BaseType is { } parent && parent.Locations.Any(location => location.IsInSource))
        {
            candidates[parent.OriginalDefinition] = false;
        }

        if (type.TypeKind == TypeKind.Class && !type.IsSealed && !type.IsAbstract && !type.IsStatic &&
            !type.GetMembers().Any(IsExtensionPoint) &&
            type.DeclaringSyntaxReferences.All(r => r.GetSyntax(context.CancellationToken) is TypeDeclarationSyntax))
        {
            candidates.TryAdd(type, true);
        }
    }

    private static bool IsExtensionPoint(ISymbol member)
    {
        return !member.IsImplicitlyDeclared &&
            (member.IsVirtual ||
             member.DeclaredAccessibility is Accessibility.Protected or
                 Accessibility.ProtectedOrInternal or Accessibility.ProtectedAndInternal);
    }

    private static void AnalyzeReturn(SymbolAnalysisContext context)
    {
        var method = (IMethodSymbol)context.Symbol;
        if (method.MethodKind != MethodKind.Ordinary || method.DeclaredAccessibility != Accessibility.Public ||
            method.IsOverride || method.IsImplicitlyDeclared || method.PartialDefinitionPart is not null ||
            method.ReturnType is not INamedTypeSymbol result)
        {
            return;
        }

        if (result.Arity == 1 && result.Name is "Task" or "ValueTask" &&
            result.ContainingNamespace.ToDisplayString() == "System.Threading.Tasks" &&
            result.TypeArguments[0] is INamedTypeSymbol awaited)
        {
            result = awaited;
        }

        bool tuple = result.IsTupleType || (result.Name is "Tuple" or "ValueTuple" &&
            result.Arity > 0 && result.ContainingNamespace.ToDisplayString() == "System");
        if (tuple && !ImplementsInterfaceMember(method))
        {
            context.ReportDiagnostic(Diagnostic.Create(TupleReturn, method.Locations[0], method.Name));
        }
    }

    private static void AnalyzeProperty(SymbolAnalysisContext context)
    {
        var property = (IPropertySymbol)context.Symbol;
        if (property is not { DeclaredAccessibility: Accessibility.Public, Type.SpecialType: SpecialType.System_String } ||
            property.IsIndexer || property.IsOverride || !IsLinkName(property.Name) ||
            ImplementsInterfaceMember(property))
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(UseUri, property.Locations[0], property.Name));
    }

    private static bool IsLinkName(string name)
    {
        return name.EndsWith("Url", StringComparison.Ordinal) ||
            name.EndsWith("Uri", StringComparison.Ordinal) ||
            name.EndsWith("URL", StringComparison.Ordinal) ||
            name.EndsWith("URI", StringComparison.Ordinal);
    }

    private static void AnalyzeParameter(SyntaxNodeAnalysisContext context)
    {
        var declaration = (ParameterSyntax)context.Node;
        if (declaration.Default is null ||
            context.SemanticModel.GetDeclaredSymbol(declaration, context.CancellationToken) is not IParameterSymbol parameter ||
            parameter.ContainingSymbol is not IMethodSymbol method ||
            method.MethodKind is not (MethodKind.Ordinary or MethodKind.Constructor) ||
            method.IsOverride || method.IsExtern || method.PartialDefinitionPart is not null ||
            ImplementsInterfaceMember(method))
        {
            return;
        }

        var token = context.Compilation.GetTypeByMetadataName("System.Threading.CancellationToken");
        if (SymbolEqualityComparer.Default.Equals(parameter.Type, token) ||
            parameter.GetAttributes().Any(IsCallerInformation))
        {
            return;
        }

        var location = declaration.Identifier.GetLocation();
        context.ReportDiagnostic(Diagnostic.Create(AvoidOptionalParameter, location, parameter.Name));
    }

    private static bool IsCallerInformation(AttributeData attribute)
    {
        return attribute.AttributeClass?.ToDisplayString() is
            "System.Runtime.CompilerServices.CallerArgumentExpressionAttribute" or
            "System.Runtime.CompilerServices.CallerFilePathAttribute" or
            "System.Runtime.CompilerServices.CallerLineNumberAttribute" or
            "System.Runtime.CompilerServices.CallerMemberNameAttribute";
    }

    private static bool ImplementsInterfaceMember(ISymbol member)
    {
        var type = member.ContainingType;
        foreach (var contract in type.AllInterfaces)
        {
            foreach (var candidate in contract.GetMembers(member.Name))
            {
                var implementation = type.FindImplementationForInterfaceMember(candidate);
                if (SymbolEqualityComparer.Default.Equals(member, implementation))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static void AnalyzeHashCode(SyntaxNodeAnalysisContext context)
    {
        var declaration = (MethodDeclarationSyntax)context.Node;
        if (declaration.Identifier.ValueText != nameof(GetHashCode) ||
            declaration.ParameterList.Parameters.Count != 0 ||
            declaration.Body is null && declaration.ExpressionBody is null ||
            context.SemanticModel.GetDeclaredSymbol(declaration, context.CancellationToken) is not IMethodSymbol method)
        {
            return;
        }

        while (method.OverriddenMethod is { } parent)
        {
            method = parent;
        }

        if (method.ContainingType.SpecialType != SpecialType.System_Object ||
            context.Compilation.GetTypeByMetadataName("System.HashCode") is not { } hashCode)
        {
            return;
        }

        var hasCombine = false;
        var hasAdd = false;
        var hasToHashCode = false;
        var hasXor = false;
        var hasResult = declaration.ExpressionBody is { Expression: not ThrowExpressionSyntax };
        foreach (var node in declaration.DescendantNodes(DescendIntoMethod))
        {
            if (node.IsKind(SyntaxKind.ExclusiveOrExpression) || node.IsKind(SyntaxKind.ExclusiveOrAssignmentExpression))
            {
                hasXor = true;
            }

            if (node is ReturnStatementSyntax)
            {
                hasResult = true;
            }

            if (node is InvocationExpressionSyntax invocation &&
                context.SemanticModel.GetOperation(invocation, context.CancellationToken) is IInvocationOperation call &&
                SymbolEqualityComparer.Default.Equals(call.TargetMethod.ContainingType, hashCode))
            {
                hasAdd |= call.TargetMethod.Name is "Add" or "AddBytes";
                if (call.Parent is not (IExpressionStatementOperation or IAssignmentOperation { Target: IDiscardOperation }))
                {
                    hasCombine |= call.TargetMethod.Name == "Combine";
                    hasToHashCode |= call.TargetMethod.Name == "ToHashCode";
                }
            }
        }

        bool usesHashCode = hasCombine || (hasAdd && hasToHashCode);
        if (hasResult && (hasXor || !usesHashCode))
        {
            context.ReportDiagnostic(Diagnostic.Create(UseHashCode, declaration.Identifier.GetLocation()));
        }
    }

    private static bool DescendIntoMethod(SyntaxNode node)
    {
        return node is not (AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax);
    }
}
