using System.Collections.Immutable;
using System.Linq;
using Acolyte.Common.Analyzers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

namespace Acolyte.CSharp.Analyzers;

/// <summary>
/// Checks C# lists, argument layout and standalone comments.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class StyleAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Comma = Rule.Create(
        CommaSite.Id,
        "Add a trailing comma",
        "Add a trailing comma after the last item",
        "Style",
        enabled: true
    );

    private static readonly DiagnosticDescriptor Arguments = Rule.Create(
        "ACO1003",
        "Review a wrapped argument list",
        "Place each argument on its own line and align the closing parenthesis with the line that opens the call",
        "Style"
    );

    private static readonly DiagnosticDescriptor Comment = Rule.Create(
        RulePolicy.CommentId,
        "Review a long comment",
        "Review these {0} comment lines and keep the explanation if it helps the reader",
        "Style"
    );

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(Comma, Arguments, Comment);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(
            AnalyzeList,
            SyntaxKind.EnumDeclaration,
            SyntaxKind.ObjectInitializerExpression,
            SyntaxKind.CollectionInitializerExpression
        );
        context.RegisterSyntaxNodeAction(AnalyzeArguments, SyntaxKind.ArgumentList);
        context.RegisterSyntaxTreeAction(AnalyzeComments);
    }

    private static void AnalyzeList(SyntaxNodeAnalysisContext context)
    {
        if (CommaSite.LastItem(context.Node) is { } last)
        {
            context.ReportDiagnostic(Diagnostic.Create(Comma, last.GetLastToken().GetLocation()));
        }
    }

    private static void AnalyzeComments(SyntaxTreeAnalysisContext context)
    {
        var text = context.Tree.GetText(context.CancellationToken);
        var previous = -2;
        var count = 0;
        var start = 0;
        var end = 0;
        foreach (var trivia in context.Tree.GetRoot(context.CancellationToken).DescendantTrivia())
        {
            context.CancellationToken.ThrowIfCancellationRequested();
            if (!trivia.IsKind(SyntaxKind.SingleLineCommentTrivia) || trivia.ToString().StartsWith("///", System.StringComparison.Ordinal))
            {
                continue;
            }

            var line = text.Lines.GetLineFromPosition(trivia.SpanStart);
            if (!string.IsNullOrWhiteSpace(text.ToString(TextSpan.FromBounds(line.Start, trivia.SpanStart))))
            {
                continue;
            }

            if (line.LineNumber != previous + 1)
            {
                ReportBlock();
                start = trivia.SpanStart;
                count = 0;
            }

            previous = line.LineNumber;
            end = trivia.Span.End;
            count++;
        }

        ReportBlock();

        void ReportBlock()
        {
            if (RulePolicy.IsLongComment(count))
            {
                var location = Location.Create(context.Tree, TextSpan.FromBounds(start, end));
                context.ReportDiagnostic(Diagnostic.Create(Comment, location, count));
            }
        }
    }

    private static void AnalyzeArguments(SyntaxNodeAnalysisContext context)
    {
        var list = (ArgumentListSyntax)context.Node;
        if (list.Parent is not (InvocationExpressionSyntax or BaseObjectCreationExpressionSyntax) ||
            list.ContainsDirectives || list.ContainsDiagnostics || list.Arguments.Count == 0 ||
            list.Ancestors().Any(n => n is ArgumentSyntax or AnonymousFunctionExpressionSyntax) ||
            list.Ancestors().OfType<StatementSyntax>().FirstOrDefault() is not { } statement)
        {
            return;
        }

        var text = list.SyntaxTree.GetText(context.CancellationToken);
        TextLine Line(int position) => text.Lines.GetLineFromPosition(position);
        string Indent(int position) => text.ToString(TextSpan.FromBounds(Line(position).Start, position));
        var opening = Line(list.OpenParenToken.SpanStart);
        string openingText = opening.ToString();
        string indent = openingText.Substring(0, openingText.Length - openingText.TrimStart().Length);
        int last = opening.LineNumber;
        int end = list.CloseParenToken.SpanStart;
        if (last == Line(end).LineNumber || !string.IsNullOrWhiteSpace(Indent(statement.SpanStart)))
        {
            return;
        }

        bool mixed = false;
        foreach (var arg in list.Arguments)
        {
            int line = Line(arg.SpanStart).LineNumber;
            if (line != Line(arg.Span.End).LineNumber)
            {
                return;
            }

            mixed |= last == line;
            last = line;
        }

        if (mixed || last == Line(end).LineNumber || Indent(end) != indent)
        {
            context.ReportDiagnostic(Diagnostic.Create(Arguments, list.GetLocation()));
        }
    }
}
