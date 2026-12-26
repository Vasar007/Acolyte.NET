using System.Collections.Immutable;
using System.Linq;
using Acolyte.Common.Analyzers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Acolyte.CSharp.Analyzers;

/// <summary>
/// Identifies direct reads of the wall clock and interactive console input.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class EnvironmentAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Clock = Rule.Create(
        RulePolicy.ClockId,
        "Use the operation's clock",
        "Consider using TimeProvider.GetUtcNow() for testable time",
        "Design"
    );

    private static readonly DiagnosticDescriptor Input = Rule.Create(
        "ACO2008",
        "Check for redirected input",
        "Review Console.ReadKey when input can be redirected",
        "Design"
    );

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(Clock, Input);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(start =>
        {
            var console = start.Compilation.GetTypeByMetadataName("System.Console");
            if (console is not null)
            {
                start.RegisterOperationAction(ctx => CheckInput(ctx, console), OperationKind.Invocation);
            }

            if (start.Compilation.GetTypeByMetadataName("System.TimeProvider") is not null)
            {
                var offset = start.Compilation.GetTypeByMetadataName(RulePolicy.DateTimeOffsetType);
                start.RegisterOperationAction(ctx => CheckClock(ctx, offset), OperationKind.PropertyReference);
            }
        });
    }

    private static void CheckClock(OperationAnalysisContext context, INamedTypeSymbol? offset)
    {
        var reference = (IPropertyReferenceOperation)context.Operation;
        var property = reference.Property;
        if (!property.IsStatic ||
            (property.ContainingType.SpecialType != SpecialType.System_DateTime &&
             !SymbolEqualityComparer.Default.Equals(property.ContainingType, offset)) ||
            !RulePolicy.IsUtcClock(property.ContainingType.ToDisplayString(), property.Name))
        {
            return;
        }

        for (var parent = reference.Parent; parent != null; parent = parent.Parent)
        {
            if (parent is INameOfOperation)
            {
                return;
            }
        }

        context.ReportDiagnostic(Diagnostic.Create(Clock, reference.Syntax.GetLocation()));
    }

    private static void CheckInput(OperationAnalysisContext context, INamedTypeSymbol console)
    {
        var call = (IInvocationOperation)context.Operation;
        if (call.TargetMethod.Name != "ReadKey" ||
            !SymbolEqualityComparer.Default.Equals(call.TargetMethod.ContainingType, console))
        {
            return;
        }

        for (IOperation? child = call; child?.Parent is { } parent; child = parent)
        {
            if (parent is ILocalFunctionOperation or IAnonymousFunctionOperation)
            {
                break;
            }

            if (parent is IConditionalOperation branch &&
                ((branch.WhenTrue == child && ChecksInput(branch.Condition, console, redirected: false)) ||
                 (branch.WhenFalse == child && ChecksInput(branch.Condition, console, redirected: true))))
            {
                return;
            }

            if (parent is IBlockOperation block && block.Operations.TakeWhile(op => op != child)
                .OfType<IConditionalOperation>().Any(condition =>
                    ChecksInput(condition.Condition, console, redirected: true) &&
                    Exits(condition.WhenTrue)))
            {
                return;
            }
        }

        context.ReportDiagnostic(Diagnostic.Create(Input, call.Syntax.GetLocation()));
    }

    private static bool Exits(IOperation operation)
    {
        if (operation is IBlockOperation { Operations.Length: > 0 } block)
        {
            operation = block.Operations[block.Operations.Length - 1];
        }

        return operation is IReturnOperation or IThrowOperation or
            IBranchOperation { BranchKind: BranchKind.Break or BranchKind.Continue };
    }

    private static bool ChecksInput(IOperation condition, INamedTypeSymbol console, bool redirected)
    {
        if (condition is IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } negation)
        {
            return ChecksInput(negation.Operand, console, !redirected);
        }

        return redirected && condition is IPropertyReferenceOperation { Property.Name: "IsInputRedirected" } check &&
            SymbolEqualityComparer.Default.Equals(check.Property.ContainingType, console);
    }
}
