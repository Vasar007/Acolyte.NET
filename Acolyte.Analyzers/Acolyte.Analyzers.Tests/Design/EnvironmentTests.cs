using System.Threading.Tasks;
using Xunit;

namespace Acolyte.Analyzers.Tests.Design;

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
    public async Task DirectRead_ReportsTheSelectedRule(string statement, string id)
    {
        string source = "using System; sealed class C { void M() { " + statement + " } }";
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
    public async Task IndirectOrGuardedRead_IsAccepted(string statement)
    {
        string source = "using System; sealed class C { void M(TimeProvider clock) { " + statement + " } }";
        Assert.Empty(await AnalyzerTest.RunAsync(source, new EnvironmentAnalyzer()));
    }

    [Theory]
    [InlineData("(int X, int Y)")]
    [InlineData("System.Tuple<int, int>")]
    [InlineData("System.Threading.Tasks.Task<(int, string)>")]
    [InlineData("System.Threading.Tasks.ValueTask<(int, int)>")]
    public async Task Return_ReportsPublicTupleResult(string type)
    {
        string source = $"public sealed class C {{ public {type} Read() => default!; }}";
        var diagnostic = Assert.Single(await AnalyzerTest.RunAsync(source, new DesignAnalyzer()));
        Assert.Equal("ACO2007", diagnostic.Id);
    }

    [Fact]
    public async Task Return_IgnoresLocalDeconstructionAndNamedTypes()
    {
        const string source = """
            public sealed record Point(int X, int Y);
    public sealed class C
    {
        private (int, int) Get() => (1, 2);
        public Point Read()
        {
            var (x, y) = Get();
            return new Point(x, y);
        }
    }
            """;

        Assert.Empty(await AnalyzerTest.RunAsync(source, new DesignAnalyzer()));
    }
}
