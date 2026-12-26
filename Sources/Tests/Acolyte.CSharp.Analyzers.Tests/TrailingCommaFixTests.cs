using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;
using Xunit;

namespace Acolyte.CSharp.Analyzers.Tests;

public sealed class TrailingCommaFixTests
{
    public TrailingCommaFixTests()
    {
    }

    [Fact]
    public void CodeFix_TargetsTheSameRoslynVersionAsTheAnalyzer()
    {
        // A newer test host can load a fix that the consumer's compiler tools cannot load.
        var analyzerReferences = typeof(StyleAnalyzer).Assembly.GetReferencedAssemblies();
        var fixReferences = typeof(TrailingCommaFix).Assembly.GetReferencedAssemblies();
        var compiler = Assert.Single(analyzerReferences, reference => reference.Name == "Microsoft.CodeAnalysis");
        var workspace = Assert.Single(fixReferences, reference => reference.Name == "Microsoft.CodeAnalysis.Workspaces");

        Assert.Equal(compiler.Version, workspace.Version);
    }

    [Theory]
    [InlineData("enum E {\r\n    One,\r\n    Two| // keep\r\n}")]
    [InlineData("class C { public int I; C Make() => new() {\n I = 12| /* keep */\n}; }")]
    [InlineData("class C { object Items = new System.Collections.Generic.List<int> {\n 1, 23|\n}; }")]
    public async Task Edit_AddsOnlyTheMissingCommaAndCompiles(string marked)
    {
        using var workspace = new AdhocWorkspace();
        var document = AddDocument(workspace, marked.Replace("|", ""));
        var diagnostic = Assert.Single(await AnalyzeAsync(document));
        var action = Assert.Single(await ActionsAsync(document, diagnostic));

        var operations = await action.GetOperationsAsync(CancellationToken.None);
        var edit = Assert.Single(operations.OfType<ApplyChangesOperation>());
        var changed = edit.ChangedSolution.GetDocument(document.Id)!;

        Assert.Equal(marked.Replace("|", ","), (await changed.GetTextAsync()).ToString());
        Assert.Empty(await AnalyzeAsync(changed));
        Assert.Null(new TrailingCommaFix().GetFixAllProvider());
    }

    [Fact]
    public async Task UnappliedDocument_PreservesTheRequestedSnapshot()
    {
        using var workspace = new AdhocWorkspace();
        var original = AddDocument(workspace, "enum E {\n One\n}");
        var pending = original.WithText(SourceText.From("enum E {\n Two\n}"));
        var diagnostic = Assert.Single(await AnalyzeAsync(pending));
        var action = Assert.Single(await ActionsAsync(pending, diagnostic));
        var operations = await action.GetOperationsAsync(CancellationToken.None);
        var edit = Assert.Single(operations.OfType<ApplyChangesOperation>());
        var changed = edit.ChangedSolution.GetDocument(original.Id)!;
        Assert.Equal("enum E {\n Two,\n}", (await changed.GetTextAsync()).ToString());
    }

    [Fact]
    public async Task EditedDocument_DoesNotReceiveAnOldAction()
    {
        using var workspace = new AdhocWorkspace();
        var document = AddDocument(workspace, "enum E {\n One\n}");
        var diagnostic = Assert.Single(await AnalyzeAsync(document));
        var action = Assert.Single(await ActionsAsync(document, diagnostic));
        const string replacement = "enum E {\n Two\n}";
        Assert.True(workspace.TryApplyChanges(document.WithText(SourceText.From(replacement)).Project.Solution));

        var operations = await action.GetOperationsAsync(CancellationToken.None);
        var edit = Assert.Single(operations.OfType<ApplyChangesOperation>());
        Assert.False(workspace.TryApplyChanges(edit.ChangedSolution));
        var current = workspace.CurrentSolution.GetDocument(document.Id)!;
        Assert.Equal(replacement, (await current.GetTextAsync()).ToString());

        Assert.Empty(await ActionsAsync(workspace.CurrentSolution.GetDocument(document.Id)!, diagnostic));
    }

    [Fact]
    public async Task SuppressedFinding_HasNoAction()
    {
        using var workspace = new AdhocWorkspace();
        var document = AddDocument(workspace, "#pragma warning disable ACO1001\nnamespace N;\nenum E {\n One\n}");
        var diagnostic = Assert.Single(await AnalyzeAsync(document));
        Assert.True(diagnostic.IsSuppressed);
        Assert.Empty(await ActionsAsync(document, diagnostic));
    }

    private static Document AddDocument(AdhocWorkspace workspace, string source)
    {
        var project = workspace.AddProject("Sample", LanguageNames.CSharp)
            .WithCompilationOptions(new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary))
            .AddMetadataReferences(AnalyzerTest.References);
        var document = project.AddDocument("Example.cs", source);
        Assert.True(workspace.TryApplyChanges(document.Project.Solution));
        return workspace.CurrentSolution.GetDocument(document.Id)!;
    }

    private static async Task<ImmutableArray<Diagnostic>> AnalyzeAsync(Document document)
    {
        var compilation = (await document.Project.GetCompilationAsync())!;
        Assert.Empty(compilation.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error));
        var options = new CompilationWithAnalyzersOptions(
            document.Project.AnalyzerOptions,
            onAnalyzerException: null,
            concurrentAnalysis: true,
            logAnalyzerExecutionTime: false,
            reportSuppressedDiagnostics: true
        );
        return await compilation.WithAnalyzers([new StyleAnalyzer()], options).GetAnalyzerDiagnosticsAsync();
    }

    private static async Task<List<CodeAction>> ActionsAsync(Document document, Diagnostic diagnostic)
    {
        var actions = new List<CodeAction>();
        var context = new CodeFixContext(document, diagnostic, (action, _) => actions.Add(action), CancellationToken.None);
        await new TrailingCommaFix().RegisterCodeFixesAsync(context);
        return actions;
    }
}
