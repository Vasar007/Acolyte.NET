using Acolyte.Common.Analyzers;
using Microsoft.CodeAnalysis;

namespace Acolyte.CSharp.Analyzers;

internal static class Rule
{
    private const string StyleCategory = "Style";
    private const string DesignCategory = "Design";
    private const string TestingCategory = "Testing";
    private const string HelpRoot = "https://github.com/Vasar007/Acolyte.NET/blob/master/Docs/Rules/CSharp/";

    internal static readonly DiagnosticDescriptor TrailingComma = Create(
        DiagnosticIds.TrailingComma,
        DiagnosticText.TrailingCommaTitle,
        "Add a trailing comma after the last item",
        StyleCategory,
        enabled: true
    );

    internal static readonly DiagnosticDescriptor TestAssemblyAccess = Create(
        DiagnosticIds.TestAssemblyAccess,
        "Keep implementation details private",
        "Review internal access for test assembly '{0}' and prefer testing the public contract",
        DesignCategory,
        enabled: true,
        customTags: [WellKnownDiagnosticTags.CompilationEnd]
    );

    internal static readonly DiagnosticDescriptor WrappedArguments = Create(
        DiagnosticIds.WrappedArguments,
        "Review a wrapped argument list",
        "Place each argument on its own line and align the closing parenthesis with the line that opens the call",
        StyleCategory
    );

    internal static readonly DiagnosticDescriptor LongComment = Create(
        DiagnosticIds.LongComment,
        "Review a long comment",
        "Review these {0} comment lines and keep the explanation if it helps the reader",
        StyleCategory
    );

    internal static readonly DiagnosticDescriptor UseHashCode = Create(
        DiagnosticIds.UseHashCode,
        "Use System.HashCode in GetHashCode",
        "Use HashCode.Combine or HashCode.Add and ToHashCode without XOR",
        DesignCategory
    );

    internal static readonly DiagnosticDescriptor SealClass = Create(
        DiagnosticIds.SealClass,
        "Seal classes without extension points",
        "Consider sealing '{0}' if callers do not need to derive from it",
        DesignCategory,
        customTags: [WellKnownDiagnosticTags.CompilationEnd]
    );

    internal static readonly DiagnosticDescriptor AvoidNestedType = Create(
        DiagnosticIds.AvoidNestedType,
        "Avoid nested types",
        "Move '{0}' to namespace scope",
        DesignCategory
    );

    internal static readonly DiagnosticDescriptor AvoidOptionalParameter = Create(
        DiagnosticIds.AvoidOptionalParameter,
        "Prefer overloads to optional parameters",
        "Require '{0}' or provide an overload that supplies its value",
        DesignCategory
    );

    internal static readonly DiagnosticDescriptor UseUri = Create(
        DiagnosticIds.UseUri,
        "Use Uri for public link properties",
        "Consider using Uri for the link property '{0}'",
        DesignCategory
    );

    internal static readonly DiagnosticDescriptor UseTimeProvider = Create(
        DiagnosticIds.UseTimeProvider,
        "Use the operation's clock",
        DiagnosticText.UseTimeProvider,
        DesignCategory
    );

    internal static readonly DiagnosticDescriptor TupleReturn = Create(
        DiagnosticIds.TupleReturn,
        "Use a named result type",
        "Consider returning a named record from '{0}' instead of a tuple",
        DesignCategory
    );

    internal static readonly DiagnosticDescriptor RedirectedInput = Create(
        DiagnosticIds.RedirectedInput,
        "Check for redirected input",
        "Review Console.ReadKey when input can be redirected",
        DesignCategory
    );

    internal static readonly DiagnosticDescriptor RecordOutput = Create(
        DiagnosticIds.RecordOutput,
        "Review sensitive strings in record output",
        "Generated record text can include the value of '{0}'",
        DesignCategory
    );

    internal static readonly DiagnosticDescriptor RequiredValue = Create(
        DiagnosticIds.RequiredValue,
        "Review required values in input models",
        "Required cannot distinguish missing '{0}' from its default value",
        DesignCategory
    );

    internal static readonly DiagnosticDescriptor TestConstructor = Create(
        DiagnosticIds.TestConstructor,
        "Declare an explicit test class constructor",
        "Declare a {0} constructor for test class '{1}'",
        TestingCategory
    );

    internal static readonly DiagnosticDescriptor TestVariable = Create(
        DiagnosticIds.TestVariable,
        "Give test variables descriptive names",
        "Replace 'sut' with a name that describes the object's role",
        TestingCategory
    );

    internal static readonly DiagnosticDescriptor TupleRow = Create(
        DiagnosticIds.TupleRow,
        "Use named types for test case rows",
        "Use a named type for test case parameter '{0}'",
        TestingCategory
    );

    internal static readonly DiagnosticDescriptor CaseSource = Create(
        DiagnosticIds.CaseSource,
        "Use a separate type for NUnit test case sources",
        "Pass a separate source type to TestCaseSource using typeof",
        TestingCategory
    );

    internal static readonly DiagnosticDescriptor TestSections = Create(
        DiagnosticIds.TestSections,
        "Use Arrange, Act and Assert sections",
        "Use Arrange, Act and Assert sections in '{0}'",
        TestingCategory
    );

    internal static readonly DiagnosticDescriptor TestName = Create(
        DiagnosticIds.TestName,
        "Name the operation, condition and expected result",
        "Name the operation, condition and expected result in '{0}'",
        TestingCategory
    );

    internal static readonly DiagnosticDescriptor FixturePolicy = Create(
        DiagnosticIds.FixturePolicy,
        "Declare the NUnit fixture and its parallel policy",
        "Declare the NUnit fixture and its parallel policy in '{0}'",
        TestingCategory
    );

    internal static readonly DiagnosticDescriptor DirectMock = Create(
        DiagnosticIds.DirectMock,
        "Create interface substitutes in a builder",
        "Create interface substitutes in a builder in '{0}'",
        TestingCategory
    );

    internal static readonly DiagnosticDescriptor AsyncWrapper = Create(
        DiagnosticIds.AsyncWrapper,
        "Review redundant async wrappers",
        "Review redundant async wrappers in '{0}'",
        TestingCategory
    );

    internal static readonly DiagnosticDescriptor TestFactory = Create(
        DiagnosticIds.TestFactory,
        "Pass constructor arguments through unchanged",
        "Pass constructor arguments through unchanged in '{0}'",
        TestingCategory
    );

    internal static readonly DiagnosticDescriptor HelperOrder = Create(
        DiagnosticIds.HelperOrder,
        "Keep private test helpers together at the end",
        "Keep private test helpers together at the end in '{0}'",
        TestingCategory
    );

    internal static readonly DiagnosticDescriptor HelperOverload = Create(
        DiagnosticIds.HelperOverload,
        "Use one helper per dependency",
        "Use one helper per dependency in '{0}'",
        TestingCategory
    );

    private static DiagnosticDescriptor Create(
        string id,
        string title,
        string message,
        string category,
        bool enabled = false,
        params string[] customTags)
    {
        return new DiagnosticDescriptor(
            id,
            title,
            message,
            category,
            DiagnosticSeverity.Info,
            enabled,
            helpLinkUri: $"{HelpRoot}{id}.md",
            customTags: customTags
        );
    }
}
