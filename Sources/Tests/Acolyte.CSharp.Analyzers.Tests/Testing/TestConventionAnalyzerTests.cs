using System;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using Xunit;

namespace Acolyte.CSharp.Analyzers.Tests.Testing;

public sealed class TestConventionAnalyzerTests
{
    private const string NUnitSourceAttribute = @"namespace NUnit.Framework
{
    public sealed class TestCaseSourceAttribute : System.Attribute
    {
        public TestCaseSourceAttribute(string name) { }
        public TestCaseSourceAttribute(System.Type type) { }
        public TestCaseSourceAttribute(System.Type type, string name) { }
    }
}
";

    public TestConventionAnalyzerTests()
    {
    }

    [Fact]
    public async Task Constructor_PartialClassWithMultipleTests_ReportsImplicitConstructorOnce()
    {
        // Arrange.

        const string source = @"using Xunit;
public partial class PriceTests
{
    [Fact] public void First() { }
}
public partial class PriceTests
{
    [Fact] public void Second() { }
}";

        // Act.

        var diagnostics = await AnalyzerTest.RunAsync(source, new TestConventionAnalyzer());

        // Assert.

        var diagnostic = Assert.Single(diagnostics);
        AssertDiagnostic(diagnostic, "ACO3001", source, "PriceTests");
        Assert.Contains("public", diagnostic.GetMessage(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Constructor_AbstractFixtureWithPublicConstructor_RequestsProtectedConstructor()
    {
        // Arrange.

        const string source = @"namespace NUnit.Framework
{
    public sealed class TestFixtureAttribute : System.Attribute { }
}
[NUnit.Framework.TestFixture]
public abstract class BaseTests
{
    public BaseTests() { }
}";

        // Act.

        var diagnostics = await AnalyzerTest.RunAsync(source, new TestConventionAnalyzer());

        // Assert.

        var diagnostic = Assert.Single(diagnostics);
        AssertDiagnostic(diagnostic, "ACO3001", source, "BaseTests");
        Assert.Contains("protected", diagnostic.GetMessage(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Constructor_PrivateMSTestConstructor_ReportsTheClass()
    {
        // Arrange.

        const string source = @"using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Microsoft.VisualStudio.TestTools.UnitTesting
{
    public sealed class TestClassAttribute : System.Attribute { }
}
[TestClass]
public class PriceTests
{
    private PriceTests() { }
}";

        // Act.

        var diagnostics = await AnalyzerTest.RunAsync(source, new TestConventionAnalyzer());

        // Assert.

        AssertDiagnostic(Assert.Single(diagnostics), "ACO3001", source, "PriceTests");
    }

    [Fact]
    public async Task Constructor_ExplicitAndStaticFixtures_AcceptsRequiredParametersAndProtectedBase()
    {
        // Arrange.

        const string source = @"using Xunit;
public abstract class BaseTests
{
    protected BaseTests() { }
    [Fact] public void Check() { }
}
public partial class PriceTests : BaseTests
{
    [Fact] public void CheckPrice() { }
}
public partial class PriceTests
{
    public PriceTests(Xunit.Abstractions.ITestOutputHelper output) { }
}
public static class UtilityTests
{
    [Fact] public static void Check() { }
}";

        // Act.

        var diagnostics = await AnalyzerTest.RunAsync(source, new TestConventionAnalyzer());

        // Assert.

        Assert.Empty(diagnostics);
    }

    [Theory]
    [InlineData("var sut = new object();", "sut")]
    [InlineData("var (@sut, other) = (1, 2);", "@sut")]
    [InlineData("foreach (var sut in new[] { 1 }) { }", "sut")]
    public async Task VariableName_DerivedFactAttribute_ReportsOnlyTheDeclaration(string body, string identifier)
    {
        // Arrange.

        string source = $@"public sealed class CheckAttribute : Xunit.FactAttribute {{ }}
public class PriceTests
{{
    public PriceTests() {{ }}
    [Check] public void CheckPrice() {{ {body} }}
}}";

        // Act.

        var diagnostics = await AnalyzerTest.RunAsync(source, new TestConventionAnalyzer());

        // Assert.

        AssertDiagnostic(Assert.Single(diagnostics), "ACO3002", source, identifier);
    }

    [Fact]
    public async Task VariableName_TestParameter_ReportsTheParameterOnce()
    {
        // Arrange.

        const string source = @"public class PriceTests
{
    public PriceTests() { }
    [Xunit.Theory, Xunit.InlineData(1)]
    public void Check(int sut) { Xunit.Assert.Equal(1, sut); }
}";

        // Act.

        var diagnostics = await AnalyzerTest.RunAsync(source, new TestConventionAnalyzer());

        // Assert.

        AssertDiagnostic(Assert.Single(diagnostics), "ACO3002", source, "sut");
    }

    [Theory]
    [InlineData("(int Price, int Tax)")]
    [InlineData("System.Tuple<int, int>")]
    [InlineData("System.ValueTuple<int, int>?")]
    public async Task TupleRow_MemberDataWithTupleParameter_ReportsTheParameter(string type)
    {
        // Arrange.

        string source = $@"using Xunit;
public class PriceTests
{{
    public PriceTests() {{ }}
    public static object[][] Cases => [];
    [Theory, MemberData(nameof(Cases))]
    public void CheckPrice({type} row) {{ }}
}}";

        // Act.

        var diagnostics = await AnalyzerTest.RunAsync(source, new TestConventionAnalyzer());

        // Assert.

        AssertDiagnostic(Assert.Single(diagnostics), "ACO3003", source, "row");
    }

    [Fact]
    public async Task TupleRow_NamedAndUntypedArguments_AllowsLocalTuplesAndDeconstruction()
    {
        // Arrange.

        const string source = @"using Xunit;
public record Price(int Amount, int Tax);
public class PriceTests
{
    public PriceTests() { }
    public static object[][] Cases => [[new Price(1, 2), 3]];
    [Theory, MemberData(nameof(Cases))]
    public void CheckPrice(Price price, object expected)
    {
        var (amount, tax) = price;
        var pair = (amount, tax);
        Assert.Equal(expected, pair.amount + pair.tax);
    }
    private void Calculate((int, int) sut) { }
}";

        // Act.

        var diagnostics = await AnalyzerTest.RunAsync(source, new TestConventionAnalyzer());

        // Assert.

        Assert.Empty(diagnostics);
    }

    [Theory]
    [InlineData("nameof(Cases)")]
    [InlineData("typeof(PriceTests), nameof(Cases)")]
    public async Task CaseSource_NUnitSourceInTheFixture_ReportsTheAttribute(string arguments)
    {
        // Arrange.

        string attribute = $"NUnit.Framework.TestCaseSource({arguments})";
        string source = NUnitSourceAttribute + $@"public class PriceTests
{{
    public PriceTests() {{ }}
    public static int[] Cases => [1, 2];
    [{attribute}]
    public void CheckPrice(int price) {{ }}
}}";

        // Act.

        var diagnostics = await AnalyzerTest.RunAsync(source, new TestConventionAnalyzer());

        // Assert.

        AssertDiagnostic(Assert.Single(diagnostics), "ACO3004", source, attribute);
    }

    [Fact]
    public async Task CaseSource_ExternalNUnitSourceWithTupleRow_ReportsOnlyTheTuple()
    {
        // Arrange.

        const string source = NUnitSourceAttribute + @"public static class Prices
{
    public static (int, int)[] Cases => [(1, 2)];
}
public class PriceTests
{
    public PriceTests() { }
    [NUnit.Framework.TestCaseSource(typeof(Prices), nameof(Prices.Cases))]
    public void CheckPrice((int, int) row) { }
}";

        // Act.

        var diagnostics = await AnalyzerTest.RunAsync(source, new TestConventionAnalyzer());

        // Assert.

        AssertDiagnostic(Assert.Single(diagnostics), "ACO3003", source, "row");
    }

    [Fact]
    public async Task Analyze_UnrelatedAttributesWithMatchingNames_IgnoresTheClass()
    {
        // Arrange.

        const string source = @"public sealed class FactAttribute : System.Attribute { }
public sealed class TestCaseSourceAttribute : System.Attribute
{
    public TestCaseSourceAttribute(string name) { }
}
public class PriceTests
{
    [Fact, TestCaseSource(""Cases"")]
    public void Calculate((int, int) sut) { }
}";

        // Act.

        var diagnostics = await AnalyzerTest.RunAsync(source, new TestConventionAnalyzer());

        // Assert.

        Assert.Empty(diagnostics);
    }

    [Fact]
    public async Task Analyze_GeneratedTests_SkipsAllRules()
    {
        // Arrange.

        const string source = @"// <auto-generated/>
public class PriceTests
{
    [Xunit.Theory] public void Check((int, int) sut) { }
}";

        // Act.

        var diagnostics = await AnalyzerTest.RunAsync(source, new TestConventionAnalyzer());

        // Assert.

        Assert.Empty(diagnostics);
    }

    #region Helper Methods

    private static void AssertDiagnostic(Diagnostic diagnostic, string id, string source, string text)
    {
        int start = source.IndexOf(text, StringComparison.Ordinal);
        Assert.Equal(id, diagnostic.Id);
        Assert.Equal(new TextSpan(start, text.Length), diagnostic.Location.SourceSpan);
    }

    #endregion
}
