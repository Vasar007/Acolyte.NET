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
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(Rule.UseTimeProvider, Rule.RedirectedInput);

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
        var reference = (IPropertyReferenceOperation) context.Operation;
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

        context.ReportDiagnostic(Diagnostic.Create(Rule.UseTimeProvider, reference.Syntax.GetLocation()));
    }

    private static void CheckInput(OperationAnalysisContext context, INamedTypeSymbol console)
    {
        var call = (IInvocationOperation) context.Operation;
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

            var preceding = ImmutableArray<IOperation>.Empty;
            bool guarded = false;
            switch (parent)
            {
                case IConditionalOperation branch when branch.Condition != child:
                    guarded = ProvesInteractive(branch.Condition, console, outcome: branch.WhenTrue == child);
                    break;
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr } pair
                    when pair.RightOperand == child:
                    guarded = ProvesInteractive(
                        pair.LeftOperand,
                        console,
                        outcome: pair.OperatorKind == BinaryOperatorKind.ConditionalAnd
                    );
                    break;
                case IWhileLoopOperation { ConditionIsTop: true, Condition: { } check } loop when loop.Body == child:
                    guarded = ProvesInteractive(check, console, outcome: true);
                    break;
                case IForLoopOperation { Condition: { } check } loop when loop.Body == child:
                    guarded = ProvesInteractive(check, console, outcome: true);
                    break;
                case IBlockOperation block:
                    preceding = block.Operations;
                    break;
                case ISwitchCaseOperation section:
                    preceding = section.Body;
                    break;
            }

            if (guarded || preceding.TakeWhile(op => op != child).OfType<IConditionalOperation>().Any(condition =>
                (Exits(condition.WhenTrue) && ProvesInteractive(condition.Condition, console, outcome: false)) ||
                (Exits(condition.WhenFalse) && ProvesInteractive(condition.Condition, console, outcome: true))))
            {
                return;
            }
        }

        context.ReportDiagnostic(Diagnostic.Create(Rule.RedirectedInput, call.Syntax.GetLocation()));
    }

    private static bool Exits(IOperation? operation)
    {
        if (operation is IBlockOperation { Operations.Length: > 0 } block)
        {
            operation = block.Operations[block.Operations.Length - 1];
        }

        return operation is IReturnOperation or IThrowOperation or
            IBranchOperation { BranchKind: BranchKind.Break or BranchKind.Continue };
    }

    /// <summary>
    /// Checks if this outcome of the condition means that nobody redirected the input.
    /// </summary>
    private static bool ProvesInteractive(IOperation condition, INamedTypeSymbol console, bool outcome)
    {
        switch (condition)
        {
            case IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } negation:
                return ProvesInteractive(negation.Operand, console, !outcome);
            case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr } pair:
                bool left = ProvesInteractive(pair.LeftOperand, console, outcome);
                bool right = ProvesInteractive(pair.RightOperand, console, outcome);
                // A true && and a false || fix the value of both operands.
                bool fixesBoth = outcome == (pair.OperatorKind == BinaryOperatorKind.ConditionalAnd);
                return fixesBoth ? left || right : left && right;
            case IPropertyReferenceOperation { Property.Name: "IsInputRedirected" } check:
                return !outcome && SymbolEqualityComparer.Default.Equals(check.Property.ContainingType, console);
            default:
                return false;
        }
    }
}
