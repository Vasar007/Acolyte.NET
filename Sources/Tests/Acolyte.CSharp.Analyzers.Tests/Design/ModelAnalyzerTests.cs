using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Acolyte.CSharp.Analyzers.Tests.Design;

public sealed class ModelAnalyzerTests
{
    public ModelAnalyzerTests()
    {
    }

    [Theory]
    [InlineData("record User(string Password);", "Password")]
    [InlineData("readonly record struct Token(string Value);", "Value")]
    [InlineData("record User { public string ApiKey; }", "ApiKey")]
    [InlineData("record User { public string RefreshToken { get; init; } }", "RefreshToken")]
    [InlineData("record User(string PasswordHash, int TokenCount);", null)]
    [InlineData("record User(object Password);", null)]
    [InlineData("record User { public string Password { private get; set; } }", "Password")]
    [InlineData("record User(string Password) { public override string ToString() => nameof(User); } record Admin(string Password) : User(Password);", "Admin")]
    [InlineData("record User(string Password) { public sealed override string ToString() => nameof(User); } record Admin(string Password) : User(Password);", null)]
    [InlineData("record User(string Password); record Admin(string Password) : User(Password);", "Password")]
    [InlineData("class User { public string Password; }", null)]
    [InlineData("record User { private string Token; public static string ApiKey; }", null)]
    [InlineData("record User(string Password) { public override string ToString() => nameof(User); }", null)]
    [InlineData("sealed record User(string Token) { private bool PrintMembers(System.Text.StringBuilder b) => false; }", null)]
    public async Task RecordOutput_GeneratedFormatter_ReportsOnlyExposedStrings(string source, string? expected)
    {
        // Arrange.

        var analyzer = new ModelAnalyzer();

        // Act.

        var diagnostics = await AnalyzerTest.RunAsync(source, analyzer);

        // Assert.

        if (expected is null)
        {
            Assert.Empty(diagnostics);
            return;
        }

        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal("ACO2009", diagnostic.Id);
        Assert.Equal(expected, source.Substring(diagnostic.Location.SourceSpan.Start, diagnostic.Location.SourceSpan.Length));
    }

    [Theory]
    [InlineData("[Required] int Count", true)]
    [InlineData("[property: Required] int Count", true)]
    [InlineData("[Required] int? Count", false)]
    [InlineData("int original", false)]
    [InlineData("[Required] int original", true)]
    public async Task Required_PositionalRecord_ChecksParameterAndProperty(string parameter, bool report)
    {
        // Arrange.

        var source = $"using System.ComponentModel.DataAnnotations; record CreateRequest({parameter});";

        // Act.

        var results = await AnalyzerTest.RunAsync(source, new ModelAnalyzer());

        // Assert.

        Assert.Equal(report?["ACO2010"] : Array.Empty<string>(), results.Select(d => d.Id));
    }

    [Theory]
    [InlineData("SignupRequest", "DateTime", true)]
    [InlineData("ClientOptions", "bool", true)]
    [InlineData("ClientOptions", "bool?", false)]
    [InlineData("ClientOptions", "string", false)]
    [InlineData("Entity", "int", false)]
    public async Task Required_InputProperty_ReportsOnlyNonNullableValueTypes(string name, string type, bool report)
    {
        // Arrange.

        var source = $@"using System;
using System.ComponentModel.DataAnnotations;
class {name}
{{
    [Required] public {type} Value {{ get; set; }}
    public int Other {{ get; set; }}
}}";

        // Act.

        var diagnostics = await AnalyzerTest.RunAsync(source, new ModelAnalyzer());

        // Assert.

        Assert.Equal(report?["ACO2010"] : Array.Empty<string>(), diagnostics.Select(d => d.Id));
    }
}
