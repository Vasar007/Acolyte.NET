namespace Acolyte.Common.Analyzers;

/// <summary>
/// Identifies diagnostics across analyzers, editor fixes and configuration files.
/// </summary>
#if ACOLYTE_COMMON
public
#else
internal
#endif
static class DiagnosticIds
{
    public const string TrailingComma = "ACO1001";
    public const string TestAssemblyAccess = "ACO1002";
    public const string WrappedArguments = "ACO1003";
    public const string LongComment = "ACO1004";

    public const string UseHashCode = "ACO2001";
    public const string SealClass = "ACO2002";
    public const string AvoidNestedType = "ACO2003";
    public const string AvoidOptionalParameter = "ACO2004";
    public const string UseUri = "ACO2005";
    public const string UseTimeProvider = "ACO2006";
    public const string TupleReturn = "ACO2007";
    public const string RedirectedInput = "ACO2008";

    public const string TestConstructor = "ACO3001";
    public const string TestVariable = "ACO3002";
    public const string TupleRow = "ACO3003";
    public const string CaseSource = "ACO3004";
}
