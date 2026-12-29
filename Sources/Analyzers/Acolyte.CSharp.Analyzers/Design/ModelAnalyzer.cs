using System;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Acolyte.CSharp.Analyzers;

/// <summary>
/// Checks generated record text and validation attributes on input models.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ModelAnalyzer : DiagnosticAnalyzer
{
    private static readonly ImmutableHashSet<string> SensitiveNames = ImmutableHashSet.Create(
        StringComparer.OrdinalIgnoreCase,
        "Password",
        "ConfirmPassword",
        "Token",
        "AccessToken",
        "RefreshToken",
        "ApiKey",
        "SecretKey",
        "ClientSecret"
    );

    /// <inheritdoc />
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(Rule.RecordOutput, Rule.RequiredValue);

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
        if (type.IsImplicitlyDeclared || type.TypeKind is not (TypeKind.Class or TypeKind.Struct))
        {
            return;
        }

        bool checkOutput = type.IsRecord && UsesGeneratedFormatter(type);
        bool checkValidation = type.Name.EndsWith("Request", StringComparison.Ordinal) ||
            type.Name.EndsWith("Options", StringComparison.Ordinal);
        if (!checkOutput && !checkValidation)
        {
            return;
        }

        if (checkOutput)
        {
            for (var current = type; current is { IsRecord: true } && PrintsMembers(current); current = current.BaseType)
            {
                if (!SymbolEqualityComparer.Default.Equals(current, type) && UsesGeneratedFormatter(current) &&
                    current.Locations.Any(l => l.IsInSource))
                {
                    // The base record already reports this chain at the original declarations.
                    break;
                }

                CheckOutput(context, type, current);
            }
        }

        if (checkValidation)
        {
            CheckValidation(context, type);
        }
    }

    private static void CheckOutput(SymbolAnalysisContext context, INamedTypeSymbol type, INamedTypeSymbol current)
    {
        foreach (var member in current.GetMembers())
        {
            if (member.DeclaredAccessibility != Accessibility.Public || member.IsStatic ||
                member.IsImplicitlyDeclared || member.IsOverride)
            {
                continue;
            }

            var value = member switch
            {
                IPropertySymbol { IsIndexer: false, GetMethod: not null } p => p.Type,
                IFieldSymbol field => field.Type,
                _ => null,
            };
            if (value?.SpecialType == SpecialType.System_String &&
                (SensitiveNames.Contains(member.Name) || member.Name == "Value" && SensitiveNames.Contains(current.Name)))
            {
                var location = SymbolEqualityComparer.Default.Equals(current, type) ? member.Locations[0] : type.Locations[0];
                context.ReportDiagnostic(Diagnostic.Create(Rule.RecordOutput, location, member.Name));
            }
        }
    }

    private static void CheckValidation(SymbolAnalysisContext context, INamedTypeSymbol type)
    {
        foreach (var property in type.GetMembers().OfType<IPropertySymbol>())
        {
            if (property.IsStatic || property.IsIndexer || property.DeclaredAccessibility != Accessibility.Public ||
                !property.Type.IsValueType || property.Type.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T)
            {
                continue;
            }

            if (HasRequired(property) || type.IsRecord && type.InstanceConstructors
                .SelectMany(c => c.Parameters)
                .Any(p => p.Name == property.Name && HasRequired(p) &&
                    p.Locations.Any(location => property.Locations.Contains(location))))
            {
                context.ReportDiagnostic(Diagnostic.Create(Rule.RequiredValue, property.Locations[0], property.Name));
            }
        }
    }

    private static bool HasRequired(ISymbol symbol)
    {
        return symbol.GetAttributes().Any(a =>
            a.AttributeClass?.ToDisplayString() == "System.ComponentModel.DataAnnotations.RequiredAttribute");
    }

    private static bool UsesGeneratedFormatter(INamedTypeSymbol type)
    {
        return type.GetMembers(nameof(ToString)).OfType<IMethodSymbol>()
            .Any(m => m.IsImplicitlyDeclared && m.IsOverride && m.Parameters.IsEmpty);
    }

    private static bool PrintsMembers(INamedTypeSymbol type)
    {
        return type.GetMembers("PrintMembers").OfType<IMethodSymbol>()
            .Any(m => m.IsImplicitlyDeclared && m.Parameters.Length == 1);
    }
}
