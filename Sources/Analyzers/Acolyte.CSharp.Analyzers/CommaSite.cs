using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Acolyte.CSharp.Analyzers;

internal static class CommaSite
{
    internal const string Id = "ACO1001";

    internal static SyntaxNode? LastItem(SyntaxNode node)
    {
        if (node.ContainsDiagnostics || node.ContainsDirectives)
        {
            return null;
        }

        return node switch
        {
            EnumDeclarationSyntax e => Last(e.OpenBraceToken, e.Members, e.CloseBraceToken),
            InitializerExpressionSyntax i when i.IsKind(SyntaxKind.ObjectInitializerExpression) ||
                i.IsKind(SyntaxKind.CollectionInitializerExpression) => Last(
                    i.OpenBraceToken,
                    i.Expressions,
                    i.CloseBraceToken
                ),
            _ => null,
        };
    }

    private static T? Last<T>(SyntaxToken open, SeparatedSyntaxList<T> items, SyntaxToken close) where T : SyntaxNode
    {
        if (items.Count == 0 || items.SeparatorCount == items.Count ||
            open.GetLocation().GetLineSpan().StartLinePosition.Line == close.GetLocation().GetLineSpan().StartLinePosition.Line)
        {
            return null;
        }

        var last = items[items.Count - 1];
        return last.GetLocation().GetLineSpan().EndLinePosition.Line == close.GetLocation().GetLineSpan().StartLinePosition.Line
            ? null
            : last;
    }
}
