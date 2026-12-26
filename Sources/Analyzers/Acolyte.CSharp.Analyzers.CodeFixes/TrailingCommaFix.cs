using System.Collections.Immutable;
using System.Composition;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Acolyte.Common.Analyzers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Text;

namespace Acolyte.CSharp.Analyzers;

/// <summary>
/// Offers a single insertion before the last item's trailing trivia.
/// </summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(TrailingCommaFix)), Shared]
public sealed class TrailingCommaFix : CodeFixProvider
{
    public override ImmutableArray<string> FixableDiagnosticIds { get; } = ImmutableArray.Create(DiagnosticIds.TrailingComma);

    public override FixAllProvider? GetFixAllProvider() => null;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        if (context.Diagnostics.Length != 1)
        {
            return;
        }

        Diagnostic diagnostic = context.Diagnostics[0];
        var document = context.Document;
        var root = await document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        if (root is null || diagnostic.Id != DiagnosticIds.TrailingComma || diagnostic.IsSuppressed ||
            diagnostic.Location.SourceTree != root.SyntaxTree || context.Span.IsEmpty)
        {
            return;
        }

        var token = root.FindToken(context.Span.Start);
        if (token.Span != context.Span || token.Parent is null ||
            !token.Parent.AncestorsAndSelf().Any(node => CommaSite.LastItem(node)?.Span.End == token.Span.End))
        {
            return;
        }

        var action = CodeAction.Create(
            DiagnosticText.TrailingCommaTitle,
            cancellation => InsertAsync(document, token.Span.End, cancellation),
            DiagnosticIds.TrailingComma
        );
        context.RegisterCodeFix(action, diagnostic);
    }

    private static async Task<Document> InsertAsync(Document document, int offset, CancellationToken cancellation)
    {
        var text = await document.GetTextAsync(cancellation).ConfigureAwait(false);
        return document.WithText(text.WithChanges(new TextChange(new TextSpan(offset, 0), ",")));
    }
}
