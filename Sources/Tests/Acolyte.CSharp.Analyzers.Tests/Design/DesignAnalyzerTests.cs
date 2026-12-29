using System;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis.Text;
using Xunit;

namespace Acolyte.CSharp.Analyzers.Tests.Design;

public sealed class DesignAnalyzerTests
{
    public DesignAnalyzerTests()
    {
    }

    [Fact]
    public async Task Sealing_IgnoresBaseClassOfGeneratedType()
    {
        var diagnostics = await AnalyzerTest.RunAsync(
            ["class PageBase { }", "class Index : PageBase { }"],
            Microsoft.CodeAnalysis.OutputKind.DynamicallyLinkedLibrary,
            new DesignAnalyzer()
        );

        Assert.Empty(diagnostics);
    }

    [Theory]
    [InlineData("")]
    [InlineData("public partial class Program { }")]
    public async Task Sealing_IgnoresImplicitEntryPoint(string generated)
    {
        var diagnostics = await AnalyzerTest.RunAsync(
            ["System.Console.WriteLine();", generated],
            Microsoft.CodeAnalysis.OutputKind.ConsoleApplication,
            new DesignAnalyzer()
        );

        Assert.Empty(diagnostics);
    }

    [Theory]
    [InlineData("=> Value.GetHashCode();")]
    [InlineData("=> System.HashCode.Combine(Value) ^ 1;")]
    [InlineData("{ int hash = Value; hash ^= 1; return hash; }")]
    [InlineData("{ var hash = new System.HashCode(); return hash.ToHashCode(); }")]
    [InlineData("{ int Unused() => System.HashCode.Combine(Value); return Value; }")]
    [InlineData("{ _ = System.HashCode.Combine(Value); return Value; }")]
    [InlineData("{ System.HashCode.Combine(Value); return Value; }")]
    [InlineData("=> HashCode.Combine(Value);")]
    [InlineData("{ var hash = new System.HashCode(); System.Action add = () => { var part = new System.HashCode(); part.Add(1); }; return hash.ToHashCode(); }")]
    public async Task ReportsCustomHashAlgorithmsOnTheOverride(string body)
    {
        // Arrange.

        var source = $@"sealed class Key
{{
    public int Value {{ get; }}
    public override int GetHashCode() {body}
}}

static class HashCode
{{
    public static int Combine(int value) => value;
}}";

        // Act & Assert.

        await AssertDiagnosticAsync(source, "ACO2001", "GetHashCode");
    }

    [Fact]
    public async Task AllowsBothHashCodePatternsAndIgnoresUnrelatedMethods()
    {
        // Arrange.

        const string source = @"using Hash = System.HashCode;

sealed class Key
{
    public override int GetHashCode() => Hash.Combine(1);
    public int GetHashCode(int value) => value;
}

struct Value
{
    public override int GetHashCode()
    {
        var hash = new Hash();
        hash.Add(1);
        return hash.ToHashCode();
    }
}

struct Basket
{
    public override int GetHashCode()
    {
        var hash = new Hash();
        System.Array.ForEach(new[] { 1, 2 }, item => hash.Add(item));
        return hash.ToHashCode();
    }
}

struct Buffer
{
    public override int GetHashCode()
    {
        var hash = new Hash();
        hash.AddBytes(new byte[] { 1 });
        return hash.ToHashCode();
    }
}

sealed class Other
{
    public new int GetHashCode() => 0;
}";

        // Act.

        var diagnostics = await AnalyzerTest.RunAsync(source, new DesignAnalyzer());

        // Assert.

        Assert.Empty(diagnostics);
    }

    [Fact]
    public async Task ReportsAnOpenConcreteClassOnceAcrossPartialDeclarations()
    {
        // Arrange.

        const string source = @"public partial class Widget { }
public partial class Widget { public int Value { get; } }";

        // Act & Assert.

        await AssertDiagnosticAsync(source, "ACO2002", "Widget");
    }

    [Fact]
    public async Task AllowsClassesWithExtensionPointsAndFileLocalSiblings()
    {
        // Arrange.

        const string source = @"abstract class Root { }
class Parent<T> { }
sealed class Leaf : Parent<int> { }
class Base { protected Base() { } }
class Hook { public virtual void Run() { } }
class DerivedBase { protected internal int State { get; } }
class Message { }
sealed class Bus { public void Send<T>(T message) where T : Message { } }
class Node<T> { }
delegate void Visit<TNode, TItem>(TNode node) where TNode : Node<TItem>;
static class Helpers { }
file sealed class Sibling { }";

        // Act.

        var diagnostics = await AnalyzerTest.RunAsync(source, new DesignAnalyzer());

        // Assert.

        Assert.Empty(diagnostics);
    }

    [Theory]
    [InlineData("private sealed class Nested { }")]
    [InlineData("public readonly record struct Nested(int Value);")]
    [InlineData("private enum Nested { Ready }")]
    [InlineData("private interface Nested { }")]
    [InlineData("private delegate void Nested();")]
    public async Task ReportsNestedTypesAtTheirNames(string declaration)
    {
        // Arrange.

        var source = $"sealed class Outer {{ {declaration} }}";

        // Act & Assert.

        await AssertDiagnosticAsync(source, "ACO2003", "Nested");
    }

    [Fact]
    public async Task ReportsAnOptionalArgumentBesideAnOptionalCancellationToken()
    {
        // Arrange.

        const string source = @"using Token = System.Threading.CancellationToken;

sealed class Reader
{
    public void Read(int count = 1, Token token = default) { }
}";

        // Act & Assert.

        await AssertDiagnosticAsync(source, "ACO2004", "count");
    }

    [Fact]
    public async Task AllowsOptionalParametersThatNoOtherAssemblyCanCompileIn()
    {
        // Arrange.

        const string source = @"sealed class Reader
{
    private Reader(int size = 1) { }
    private static void Read(int count = 1) { }
    public static void Open(System.Threading.CancellationToken? token = null) { }
}";

        // Act.

        var diagnostics = await AnalyzerTest.RunAsync(source, new DesignAnalyzer());

        // Assert.

        Assert.Empty(diagnostics);
    }

    [Fact]
    public async Task ReportsOptionalConstructorParametersEvenWithASimilarlyNamedType()
    {
        // Arrange.

        const string source = @"struct CancellationToken { }

sealed class Reader
{
    public Reader(CancellationToken token = default) { }
}";

        // Act & Assert.

        await AssertDiagnosticAsync(source, "ACO2004", "token");
    }

    [Fact]
    public async Task AllowsCallerInformationAndInheritedMethodSignatures()
    {
        // Arrange.

        const string source = @"using System.Runtime.CompilerServices;

interface IWriter { void Send(int value); }
abstract class Base { public abstract void Open(bool reset); }

sealed class Writer : Base, IWriter
{
    public void Send(int value = 0) { }
    public override void Open(bool reset = true) { }
    public void Log(
        string message,
        [CallerMemberName] string member = """",
        [CallerFilePath] string file = """",
        [CallerLineNumber] int line = 0,
        [CallerArgumentExpression(""message"")] string? expression = null)
    {
    }
}";

        // Act.

        var diagnostics = await AnalyzerTest.RunAsync(source, new DesignAnalyzer());

        // Assert.

        Assert.Empty(diagnostics);
    }

    [Theory]
    [InlineData("Url")]
    [InlineData("Uri")]
    [InlineData("RequestURI")]
    [InlineData("BaseURL")]
    [InlineData("ProfileUrl")]
    public async Task ReportsPublicStringLinks(string name)
    {
        // Arrange.

        var source = $"public sealed class Page {{ public string? {name} {{ get; }} }}";

        // Act & Assert.

        await AssertDiagnosticAsync(source, "ACO2005", name);
    }

    [Fact]
    public async Task ReportsAnInterfaceLinkOnlyOnTheOriginalContract()
    {
        // Arrange.

        const string source = @"public interface IPage { string? Url { get; } }
public abstract class Page : IPage { public abstract string? Url { get; } }
public sealed class Home : Page { public override string? Url { get; } }";

        // Act & Assert.

        await AssertDiagnosticAsync(source, "ACO2005", "Url");
    }

    [Fact]
    public async Task ReportsAPartialLinkOnlyOnItsDefinition()
    {
        // Arrange.

        const string source = @"public sealed partial class Page { public partial string Url { get; } }
public sealed partial class Page { public partial string Url => string.Empty; }";

        // Act & Assert.

        await AssertDiagnosticAsync(source, "ACO2005", "Url");
    }

    [Fact]
    public async Task AllowsTypedLinksInternalRawTextAndUnrelatedNames()
    {
        // Arrange.

        const string source = @"public sealed class Page
{
    public System.Uri? ProfileUrl { get; }
    internal string? RawUrl { get; }
    public string? UrlTemplate { get; }
    public string? Curl { get; }
    public string? Link { get; }
}";

        // Act.

        var diagnostics = await AnalyzerTest.RunAsync(source, new DesignAnalyzer());

        // Assert.

        Assert.Empty(diagnostics);
    }

    [Fact]
    public async Task IgnoresGeneratedCode()
    {
        // Arrange.

        const string source = @"// <auto-generated/>
public class Page
{
    public string? Url { get; }
    public override int GetHashCode() => 0;
    public void Run(int count = 1) { }
    private struct Nested { }
}";

        // Act.

        var diagnostics = await AnalyzerTest.RunAsync(source, new DesignAnalyzer());

        // Assert.

        Assert.Empty(diagnostics);
    }

    #region Helper Methods

    private static async Task AssertDiagnosticAsync(string source, string id, string identifier)
    {
        var diagnostics = await AnalyzerTest.RunAsync(source, new DesignAnalyzer());

        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal(id, diagnostic.Id);
        var start = source.IndexOf(identifier, StringComparison.Ordinal);
        Assert.Equal(new TextSpan(start, identifier.Length), diagnostic.Location.SourceSpan);
    }

    #endregion
}
