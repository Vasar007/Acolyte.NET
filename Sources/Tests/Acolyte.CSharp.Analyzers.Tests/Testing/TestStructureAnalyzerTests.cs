using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Acolyte.CSharp.Analyzers.Tests.Testing;

public sealed class TestStructureAnalyzerTests
{
    private const string Fixture = @"using System;
using System.Threading.Tasks;
using Xunit;
public class Tests
{
    [Fact]
    public void Load_Empty_ReturnsZero()
    {
        // Arrange, Act & Assert.

        BODY
    }
    HELPERS
}";

    public TestStructureAnalyzerTests()
    {
    }

    [Theory]
    [InlineData("// Arrange, Act & Assert.", true)]
    [InlineData("// Arrange.\n\nint x = 1;\n// Act & Assert.", true)]
    [InlineData("// Arrange & Act.\n\nint x = 1;\n// Assert.", true)]
    [InlineData("// Arrange.\n\nint x = 1;\n// Act.\n\nx++;\n// Assert.", true)]
    [InlineData("// Arrange + Act + Assert.", false)]
    [InlineData("// Arrange, Act & Assert", false)]
    [InlineData("// Assert.", false)]
    [InlineData("", false)]
    public async Task Sections_CombinedOrSeparate_ChecksOrderAndPunctuation(string heading, bool valid)
    {
        // Arrange.

        var source = Sample().Replace("// Arrange, Act & Assert.", heading, StringComparison.Ordinal);

        // Act.

        var results = await AnalyzerTest.RunAsync(source, new TestStructureAnalyzer());

        // Assert.

        Assert.Equal(valid ? Array.Empty<string>() : ["ACO3005"], results.Select(d => d.Id));
    }

    [Fact]
    public async Task Method_MissingSpacingAndNameParts_ReportsBoth()
    {
        // Arrange.

        var source = "[Xunit.Fact] public void Load() {\n// Arrange, Act & Assert.\nreturn; }";

        // Act.

        var results = await AnalyzerTest.RunAsync("class Tests {" + source + "}", new TestStructureAnalyzer());

        // Assert.

        Assert.Equal(["ACO3005", "ACO3006"], results.Select(d => d.Id));
    }

    [Theory]
    [InlineData("", false)]
    [InlineData("[TestFixture]", false)]
    [InlineData("[Parallelizable]", false)]
    [InlineData("[TestFixture, Parallelizable, NonParallelizable]", false)]
    [InlineData("[TestFixture, Parallelizable]", true)]
    [InlineData("[TestFixture, NonParallelizable]", true)]
    public async Task Fixture_ExplicitNUnitAttributes_RequiresOnePolicy(string attributes, bool valid)
    {
        // Arrange.

        var source = $@"using NUnit.Framework;
namespace NUnit.Framework
{{
    public class TestAttribute : System.Attribute {{ }}
    public class TestFixtureAttribute : System.Attribute {{ }}
    public class ParallelizableAttribute : System.Attribute {{ }}
    public class NonParallelizableAttribute : System.Attribute {{ }}
}}
{attributes}
class Tests {{ [Test] public void Load_Empty_ReturnsZero() {{ }} }}";

        // Act.

        var results = await AnalyzerTest.RunAsync(source, new TestStructureAnalyzer());

        // Assert.

        Assert.Equal(valid ? Array.Empty<string>() : ["ACO3007"], results.Select(d => d.Id));
    }

    [Theory]
    [InlineData("NSubstitute.Substitute.For<IDisposable>()", true)]
    [InlineData("AutoFixture.FixtureFreezer.Freeze<IDisposable>()", true)]
    [InlineData("AutoFixture.SpecimenFactory.Create<IDisposable>()", true)]
    [InlineData("AutoFixture.SpecimenFactory.Create<object>()", false)]
    [InlineData("AutoFixture.SpecimenFactory.Create<System.Collections.Generic.IReadOnlyList<int>>()", false)]
    [InlineData("AutoFixture.SpecimenFactory.Create<System.Collections.Generic.ISet<int>>()", false)]
    [InlineData("NSubstitute.Substitute.For<System.Collections.Generic.IReadOnlyList<int>>()", true)]
    [InlineData("Other.Substitute.For<IDisposable>()", false)]
    public async Task Mock_CalledInTestOrBuilder_ChecksOnlyInterfaceInFixture(string call, bool report)
    {
        // Arrange.

        var source = Sample(call + ";") + $@"
class Builder {{ public void Build() {{ {call}; }} }}
namespace Other {{ static class Substitute {{ public static T For<T>() => default; }} }}
namespace NSubstitute {{ static class Substitute {{ public static T For<T>() => default; }} }}
namespace AutoFixture
{{
    static class FixtureFreezer {{ public static T Freeze<T>() => default; }}
    static class SpecimenFactory {{ public static T Create<T>() => default; }}
}}";

        // Act.

        var results = await AnalyzerTest.RunAsync(source, new TestStructureAnalyzer());

        // Assert.

        Assert.Equal(report?["ACO3008"] : Array.Empty<string>(), results.Select(d => d.Id));
    }

    [Theory]
    [InlineData("Func<Task> run = async () => await Task.Delay(1);", true)]
    [InlineData("Func<Task<int>> run = async () => await Task.FromResult(1);", true)]
    [InlineData("Func<Task> run = async () => await Task.FromResult(1);", true)]
    [InlineData("Func<Task> run = () => Task.Delay(1);", false)]
    [InlineData("Func<Task> run = async () => await ValueTask.FromResult(1);", false)]
    [InlineData("Func<Task<object>> run = async () => await Task.FromResult(1);", false)]
    [InlineData("Func<Task> run = async () => { await Task.Delay(1); };", false)]
    [InlineData("Func<Task> run = async () => await Task.Delay(await Task.FromResult(1));", false)]
    [InlineData("Func<Task> run = async () => await (await Task.FromResult(Task.CompletedTask)).WaitAsync(TimeSpan.Zero);", false)]
    [InlineData("Func<Task> run = async () => await Task.Run(async () => { await Task.Yield(); });", true)]
    public async Task Wrapper_ReturnTypeMatches_ReportsOnlySimpleTaskCalls(string body, bool report)
    {
        // Arrange.

        var source = Sample(body);

        // Act.

        var results = await AnalyzerTest.RunAsync(source, new TestStructureAnalyzer());

        // Assert.

        Assert.Equal(report?["ACO3009"] : Array.Empty<string>(), results.Select(d => d.Id));
    }

    [Theory]
    [InlineData("private object CreateWithAllArguments(object x) => x;", "")]
    [InlineData("private object CreateWithAllArguments(object x = null) => x;", "ACO3010")]
    [InlineData("private object CreateWithAllArguments(object x) => x ?? new object();", "ACO3010")]
    [InlineData("private void CreateA() { } private void CreateA(int x) { }", "ACO3012,ACO3012")]
    [InlineData("protected void CreateA() { } private void CreateB() { }", "")]
    [InlineData("private void CreateA() { } protected void CreateB() { }", "")]
    [InlineData("private protected void CreateA() { } private void CreateB() { }", "")]
    [InlineData("private void CreateA(int x = 0) { }", "")]
    [InlineData("[Obsolete] private void First() { } private void Second() { }", "")]
    [InlineData("private void First() { } [Obsolete] void Second() { }", "")]
    [InlineData("private void First() { } [Obsolete] public void Second() { }", "ACO3011")]
    public async Task Helpers_InsideRegion_ChecksDefaultsAndOverloads(string helpers, string expected)
    {
        // Arrange.

        var source = Sample(helpers: "#region Helper Methods\n" + helpers + "\n#endregion");

        // Act.

        var results = await AnalyzerTest.RunAsync(source, new TestStructureAnalyzer());

        // Assert.

        Assert.Equal(expected, string.Join(",", results.Select(d => d.Id)));
    }

    [Theory]
    [InlineData("private void Helper() { }")]
    [InlineData("#region Helper Methods\nprivate void Helper() { }\n#endregion\npublic void Run() { }")]
    public async Task Helpers_OutsideFinalRegion_ReportsOnce(string helpers)
    {
        // Arrange.

        var source = Sample(helpers: helpers);

        // Act.

        var results = await AnalyzerTest.RunAsync(source, new TestStructureAnalyzer());

        // Assert.

        Assert.Equal("ACO3011", Assert.Single(results).Id);
    }

    [Fact]
    public async Task Helpers_ProtectedDisposeBeforeRegion_AcceptsPrivateHelper()
    {
        // Arrange.

        var source = Sample(helpers: @"protected virtual void Dispose(bool disposing) { }
#region Helper Methods
private void H() { }
#endregion");

        // Act.

        var diagnostics = await AnalyzerTest.RunAsync(source, new TestStructureAnalyzer());

        // Assert.

        Assert.Empty(diagnostics);
    }

    #region Helper Methods

    private static string Sample(string body = "return;", string helpers = "")
    {
        return Fixture.Replace("BODY", body, StringComparison.Ordinal)
            .Replace("HELPERS", helpers, StringComparison.Ordinal);
    }

    #endregion
}
