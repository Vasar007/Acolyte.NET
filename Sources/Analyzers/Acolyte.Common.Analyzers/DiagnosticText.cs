namespace Acolyte.Common.Analyzers;

/// <summary>
/// Keeps messages that multiple components display in sync.
/// </summary>
#if ACOLYTE_COMMON
public
#else
internal
#endif
static class DiagnosticText
{
    public const string TrailingCommaTitle = "Add a trailing comma";
    public const string UseTimeProvider = "Consider using TimeProvider.GetUtcNow() for testable time";
}
