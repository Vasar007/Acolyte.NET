using System.Threading.Tasks;
using Xunit;

namespace Acolyte.CSharp.Analyzers.Tests;

public sealed class StyleTests
{
    public StyleTests()
    {
    }

    [Theory]
    [InlineData("enum E {\n A,\n B\n}", "B")]
    [InlineData("class C { public int I; C Make() => new() {\n I = 12 // last\n}; }", "12")]
    [InlineData("class C { object Items = new System.Collections.Generic.List<int> {\n 1, 23\n}; }", "23")]
    public async Task TrailingComma_ReportsOnlyTheLastToken(string source, string token)
    {
        var diagnostic = Assert.Single(await AnalyzerTest.RunAsync(source, new StyleAnalyzer()));
        Assert.Equal("ACO1001", diagnostic.Id);
        Assert.Equal(token, source.Substring(diagnostic.Location.SourceSpan.Start, diagnostic.Location.SourceSpan.Length));
    }

    [Theory]
    [InlineData("enum E { A, B }")]
    [InlineData("enum E {\n A, B }")]
    [InlineData("class C { string M() {\n    return string.Empty\n        .PadLeft(\n            4\n        );\n} }")]
    [InlineData("enum E {\n A,\n B,\n}")]
    [InlineData("enum E {\n}")]
    [InlineData("enum E {\n#if false\n A,\n#endif\n B\n}")]
    [InlineData("class C { int[] Items = new int[] {\n 1,2\n}; }")]
    [InlineData("/// a\n/// b\n/// c\n/// d\nclass C {}")]
    [InlineData("// a\n// b\n// c\n\n// d\nclass C {}")]
    [InlineData("class C { string S = \"\"\"\n// a\n// b\n// c\n// d\n\"\"\"; }")]
    [InlineData("#if false\n// a\n// b\n// c\n// d\n#endif\nclass C {}")]
    [InlineData("class C { void M() {\n    M(\n    );\n} }")]
    [InlineData("class C { void M(int a, int b) {\n    M(\n        1,\n        2\n    );\n} }")]
    [InlineData("class C { void M(int a, int b) {\n    M(1, 2);\n} }")]
    public async Task Style_LeavesOtherFormsAlone(string source)
    {
        Assert.Empty(await AnalyzerTest.RunAsync(source, new StyleAnalyzer()));
    }

    [Fact]
    public async Task Comment_ReportsTheEntireBlockOnce()
    {
        const string block = "// a\r\n// b\r\n// c\r\n// d\r\n// e";
        const string source = block + "\r\nclass C {}";
        var diagnostic = Assert.Single(await AnalyzerTest.RunAsync(source, new StyleAnalyzer()));
        Assert.Equal("ACO1004", diagnostic.Id);
        Assert.Equal(block.Length, diagnostic.Location.SourceSpan.Length);
    }

    [Theory]
    [InlineData("// Copyright 2026 Example\n// a\n// b\n// c\nclass C { }", 0)]
    [InlineData("#pragma warning disable CS1591\n\n// a\n// b\n// c\n// Licensed under MIT.\n\nusing System;", 0)]
    [InlineData("/* Build team */\n// SPDX-License-Identifier: MIT\n// a\n// b\n// c\nclass C { }", 0)]
    [InlineData("// A license server processes each request.\n// a\n// b\n// c\nclass C { }", 1)]
    [InlineData("// Copyright 2026 Example\n// a\n// b\n// c\n\n// a\n// b\n// c\n// d\nclass C { }", 1)]
    [InlineData("class C { }\n// Copyright 2026 Example\n// a\n// b\n// c", 1)]
    [InlineData("class C\n{\n    // Copyright 2026 Example\n    // a\n    // b\n    // c\n}", 1)]
    public async Task Comment_SkipsOnlyALicenseHeader(string source, int expected)
    {
        var diagnostics = await AnalyzerTest.RunAsync(source, new StyleAnalyzer());

        Assert.Equal(expected, diagnostics.Length);
    }

    [Theory]
    [InlineData("1,\n        2\n    ")]
    [InlineData("\n        1, 2\n    ")]
    [InlineData("\n        1,\n        2")]
    [InlineData("\n        1,\n        2\n  ")]
    public async Task Call_ReportsMixedLayout(string args)
    {
        string source = "class C { void M(int a, int b) {\n    M(" + args + ");\n} }";
        var diagnostic = Assert.Single(await AnalyzerTest.RunAsync(source, new StyleAnalyzer()));
        Assert.Equal("ACO1003", diagnostic.Id);
    }

    [Theory]
    [InlineData("Example.Tests", true)]
    [InlineData("Example.unittests", true)]
    [InlineData("Example.IntegrationTests", true)]
    [InlineData("Example.Tests.Adapter", false)]
    [InlineData("Example.Api", false)]
    public async Task Access_RecognizesTestAssemblyNames(string friend, bool expected)
    {
        string source = $"[assembly:System.Runtime.CompilerServices.InternalsVisibleTo(\"{friend}\")]";
        var diagnostics = await AnalyzerTest.RunAsync(source, new TestAccessAnalyzer());
        if (expected)
        {
            var diagnostic = Assert.Single(diagnostics);
            Assert.Equal("ACO1002", diagnostic.Id);
            Assert.Contains(friend, diagnostic.GetMessage());
        }
        else
        {
            Assert.Empty(diagnostics);
        }
    }
}
