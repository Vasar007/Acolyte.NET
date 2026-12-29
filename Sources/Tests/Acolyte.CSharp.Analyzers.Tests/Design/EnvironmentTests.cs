using System.Threading.Tasks;
using Xunit;

namespace Acolyte.CSharp.Analyzers.Tests.Design;

public sealed class EnvironmentTests
{
    public EnvironmentTests()
    {
    }

    [Theory]
    [InlineData("var time = DateTime.UtcNow;", "ACO2006")]
    [InlineData("var time = DateTimeOffset.UtcNow;", "ACO2006")]
    [InlineData("Console.ReadKey(true);", "ACO2008")]
    [InlineData("if (Console.IsInputRedirected) Console.ReadKey();", "ACO2008")]
    [InlineData("if (!Console.IsInputRedirected) return; Console.ReadKey();", "ACO2008")]
    [InlineData("if (!Console.IsInputRedirected || Ready) Console.ReadKey();", "ACO2008")]
    [InlineData("if (Console.IsInputRedirected && Ready) return; Console.ReadKey();", "ACO2008")]
    [InlineData("if (!(Console.IsInputRedirected && Ready)) Console.ReadKey();", "ACO2008")]
    [InlineData("_ = Console.IsInputRedirected && Console.ReadKey().Key == ConsoleKey.Q;", "ACO2008")]
    [InlineData("while (Console.IsInputRedirected) Console.ReadKey();", "ACO2008")]
    [InlineData("for (int i = 0; i < 2; i++) Console.ReadKey();", "ACO2008")]
    [InlineData("for (Console.ReadKey(); !Console.IsInputRedirected;) { }", "ACO2008")]
    [InlineData("if (Console.IsInputRedirected) Console.WriteLine(); else return; Console.ReadKey();", "ACO2008")]
    [InlineData("do Console.ReadKey(); while (!Console.IsInputRedirected);", "ACO2008")]
    [InlineData("switch (1) { case 0: if (Ready) break; Console.ReadKey(); break; }", "ACO2008")]
    public async Task DirectRead_ReportsTheSelectedRule(string statement, string id)
    {
        string source = "using System; sealed class C { static bool Ready => true; void M() { " + statement + " } }";
        var diagnostic = Assert.Single(await AnalyzerTest.RunAsync(source, new EnvironmentAnalyzer()));
        Assert.Equal(id, diagnostic.Id);
    }

    [Theory]
    [InlineData("var time = clock.GetUtcNow();")]
    [InlineData("var name = nameof(DateTime.UtcNow);")]
    [InlineData("if (!Console.IsInputRedirected) Console.ReadKey();")]
    [InlineData("if (Console.IsInputRedirected) { return; } Console.ReadKey();")]
    [InlineData("if (Console.IsInputRedirected) { Console.WriteLine(1); return; } Console.ReadKey();")]
    [InlineData("if (Console.IsInputRedirected) return; else Console.ReadKey();")]
    [InlineData("if (Console.IsInputRedirected) throw new Exception(); Console.ReadKey();")]
    [InlineData("while (true) { if (Console.IsInputRedirected) break; Console.ReadKey(); }")]
    [InlineData("while (true) { if (Console.IsInputRedirected) continue; Console.ReadKey(); }")]
    [InlineData("if (!Console.IsInputRedirected && Ready) Console.ReadKey();")]
    [InlineData("if (Ready && !Console.IsInputRedirected) Console.ReadKey();")]
    [InlineData("if (Console.IsInputRedirected || Ready) return; Console.ReadKey();")]
    [InlineData("if (!(Console.IsInputRedirected || Ready)) Console.ReadKey();")]
    [InlineData("_ = !Console.IsInputRedirected && Console.ReadKey().Key == ConsoleKey.Q;")]
    [InlineData("_ = Console.IsInputRedirected || Console.ReadKey().Key == ConsoleKey.Q;")]
    [InlineData("while (!Console.IsInputRedirected) { Console.ReadKey(); }")]
    [InlineData("for (int i = 0; i < 2 && !Console.IsInputRedirected; i++) Console.ReadKey();")]
    [InlineData("if (!Console.IsInputRedirected && Ready) Console.WriteLine(); else return; Console.ReadKey();")]
    [InlineData("switch (1) { case 0: if (Console.IsInputRedirected) break; Console.ReadKey(); break; }")]
    public async Task IndirectOrGuardedRead_IsAccepted(string statement)
    {
        string source = "using System; sealed class C { static bool Ready => true; void M(TimeProvider clock) { " + statement + " } }";
        Assert.Empty(await AnalyzerTest.RunAsync(source, new EnvironmentAnalyzer()));
    }

    [Theory]
    [InlineData("(int X, int Y)")]
    [InlineData("System.Tuple<int, int>")]
    [InlineData("System.Threading.Tasks.Task<(int, string)>")]
    [InlineData("System.Threading.Tasks.ValueTask<(int, int)>")]
    [InlineData("(int X, int Y)?")]
    [InlineData("System.Threading.Tasks.Task<(int X, int Y)?>")]
    public async Task Return_ReportsPublicTupleResult(string type)
    {
        string source = $"public sealed class C {{ public {type} Read() => default!; }}";
        var diagnostic = Assert.Single(await AnalyzerTest.RunAsync(source, new DesignAnalyzer()));
        Assert.Equal("ACO2007", diagnostic.Id);
    }

    [Fact]
    public async Task Return_IgnoresLocalDeconstructionAndNamedTypes()
    {
        const string source = @"public sealed record Point(int X, int Y);
public sealed class C
{
    private (int, int) Get() => (1, 2);
    public Point Read()
    {
        var (x, y) = Get();
        return new Point(x, y);
    }
}";

        Assert.Empty(await AnalyzerTest.RunAsync(source, new DesignAnalyzer()));
    }
}
