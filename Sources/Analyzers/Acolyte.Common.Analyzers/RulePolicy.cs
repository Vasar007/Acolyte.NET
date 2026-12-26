using System;
using System.Linq;

namespace Acolyte.Common.Analyzers;

/// <summary>
/// Defines checks that use names and counts after a language adapter resolves the symbols.
/// </summary>
#if ACOLYTE_COMMON
public
#else
internal
#endif
static class RulePolicy
{
    public const string TestAssemblyId = "ACO1002";
    public const string CommentId = "ACO1004";
    public const string LinkId = "ACO2005";
    public const string ClockId = "ACO2006";
    public const string TestVariableId = "ACO3002";

    internal const string NUnitCaseSource = "NUnit.Framework.TestCaseSourceAttribute";
    internal const string DateTimeOffsetType = "System.DateTimeOffset";

    public static bool IsTestAssembly(string name, string? configured)
    {
        if (name.Length == 0)
        {
            return false;
        }

        if (configured is not null)
        {
            return configured.Split(',').Any(value => name.Equals(value.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        return name.EndsWith(".Tests", StringComparison.OrdinalIgnoreCase) ||
            name.EndsWith(".UnitTests", StringComparison.OrdinalIgnoreCase) ||
            name.EndsWith(".IntegrationTests", StringComparison.OrdinalIgnoreCase);
    }

    public static bool IsLongComment(int count)
    {
        return count > 3;
    }

    public static bool IsLinkName(string name)
    {
        return name.EndsWith("Url", StringComparison.Ordinal) ||
            name.EndsWith("Uri", StringComparison.Ordinal) ||
            name.EndsWith("URL", StringComparison.Ordinal) ||
            name.EndsWith("URI", StringComparison.Ordinal);
    }

    public static bool IsUtcClock(string typeFullName, string memberName)
    {
        return memberName == "UtcNow" && typeFullName is "System.DateTime" or DateTimeOffsetType;
    }

    public static bool IsTestAttribute(string fullName)
    {
        return fullName is "Xunit.FactAttribute" or "Xunit.TheoryAttribute" or
            "NUnit.Framework.TestAttribute" or "NUnit.Framework.TestCaseAttribute" or
            NUnitCaseSource or "NUnit.Framework.TheoryAttribute" or
            "Microsoft.VisualStudio.TestTools.UnitTesting.TestMethodAttribute";
    }

    public static bool IsTestVariable(string name)
    {
        return name == "sut";
    }
}
