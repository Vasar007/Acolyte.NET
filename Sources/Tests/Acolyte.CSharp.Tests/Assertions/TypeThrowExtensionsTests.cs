using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Acolyte.Assertions;
using Xunit;

namespace Acolyte.Tests.Assertions;

public sealed class TypeThrowExtensionsTests
{
    public TypeThrowExtensionsTests()
    {
    }

    [Fact]
    public void ThrowIfIsAssignableTo_ForDerivedType_ShouldRejectOnlyTheForwardAssignment()
    {
        var derivedType = typeof(MemoryStream);
        var baseType = typeof(Stream);

        Assert.Throws<ArgumentException>(nameof(derivedType), () => derivedType.ThrowIfIsAssignableTo(baseType));
        Assert.Throws<ArgumentException>(
            "candidate",
            () => derivedType.ThrowIfIsAssignableTo(baseType, paramName: "candidate")
        );
        Assert.Same(baseType, baseType.ThrowIfIsAssignableTo(derivedType));
    }

    [Fact]
    public void ThrowIfIsAssignableTo_ForSameType_ShouldKeepAnExplicitNullName()
    {
        var source = typeof(string);

        var error = Assert.Throws<ArgumentException>(() => source.ThrowIfIsAssignableTo(source, paramName: null));

        Assert.Null(error.ParamName);
    }

    [Fact]
    public void ThrowIfIsAssignableTo_ForNullTarget_ShouldReportTheTarget()
    {
        var source = typeof(int);

        Assert.Throws<ArgumentNullException>("targetType", () => source.ThrowIfIsAssignableTo(null));
    }

    [Fact]
    public void ThrowIfDisposable_ForNullType_ShouldReportTheCallerExpression()
    {
        Type?[] candidates = [null];

        Assert.Throws<ArgumentNullException>("candidates[0]", () => candidates[0].ThrowIfDisposable());
    }

    [Fact]
    public void ThrowIfDisposable_ForImplementation_ShouldKeepTheExplicitName()
    {
        var source = typeof(CancellationTokenSource);
        const string label = "resource";

        Assert.Throws<ArgumentException>(label, () => source.ThrowIfDisposable(paramName: label));
    }

    [Fact]
    public void ThrowIfDisposable_ForUnrelatedInterface_ShouldReturnTheInput()
    {
        var source = typeof(IAsyncDisposable);

        Assert.Same(source, source.ThrowIfDisposable());
    }

    [Fact]
    public void ThrowIfIsAssignableFrom_WithDerivedType_ShouldReportTheReceivingType()
    {
        var derivedType = typeof(MemoryStream);
        var baseType = typeof(Stream);

        var error = Assert.Throws<ArgumentException>(nameof(baseType), () => baseType.ThrowIfIsAssignableFrom(derivedType));
        Assert.Contains($"'{derivedType}' must not be assignable to '{baseType}'", error.Message);
        Assert.Same(derivedType, derivedType.ThrowIfIsAssignableFrom(baseType));
    }

    [Fact]
    public void RequiredAssignment_WithInterface_ShouldRespectTheDirection()
    {
        var contract = typeof(IDisposable);
        var implementation = typeof(CancellationTokenSource);

        Assert.Same(implementation, implementation.ThrowIfIsNotAssignableTo(contract));
        Assert.Same(contract, contract.ThrowIfIsNotAssignableFrom(implementation));
        var error = Assert.Throws<ArgumentException>(nameof(contract), () => contract.ThrowIfIsNotAssignableTo(implementation));
        Assert.Contains($"'{contract}' must be assignable to '{implementation}'", error.Message);
        Assert.Throws<ArgumentException>(
            nameof(implementation),
            () => implementation.ThrowIfIsNotAssignableFrom(contract)
        );
    }

    [Fact]
    public void AssignmentGuards_WithCustomMessage_ShouldKeepTheMessageAndName()
    {
        const string message = "Invalid stream.";
        const string label = "parameter";
        var derivedType = typeof(MemoryStream);
        var baseType = typeof(Stream);

        var to = Assert.Throws<ArgumentException>(
            label,
            () => derivedType.ThrowIfIsAssignableTo(baseType, message, label)
        );
        var from = Assert.Throws<ArgumentException>(
            nameof(baseType),
            () => baseType.ThrowIfIsAssignableFrom(derivedType, message)
        );
        var notTo = Assert.Throws<ArgumentException>(
            nameof(baseType),
            () => baseType.ThrowIfIsNotAssignableTo(derivedType, message)
        );
        var notFrom = Assert.Throws<ArgumentException>(
            null,
            () => derivedType.ThrowIfIsNotAssignableFrom(baseType, message, paramName: null)
        );

        Assert.StartsWith(message, to.Message);
        Assert.StartsWith(message, from.Message);
        Assert.StartsWith(message, notTo.Message);
        Assert.Equal(message, notFrom.Message);
        Assert.Same(derivedType, derivedType.ThrowIfIsNotAssignableTo(baseType, message));
        Assert.Same(derivedType, derivedType.ThrowIfIsAssignableFrom(baseType, message));
        Assert.Same(baseType, baseType.ThrowIfIsNotAssignableFrom(derivedType, message));
    }

    [Fact]
    public void AssignmentGuards_WithNullArguments_ShouldNameTheInvalidArgument()
    {
        Type? missing = null;
        var source = typeof(int);

        Assert.Throws<ArgumentNullException>(nameof(missing), () => missing.ThrowIfIsNotAssignableFrom(source));
        Assert.Throws<ArgumentNullException>("targetType", () => source.ThrowIfIsAssignableFrom(null));
        Assert.Throws<ArgumentNullException>(null, () => missing.ThrowIfDisposable("Bad type.", paramName: null));
    }

    [Fact]
    public void TypeGuards_WithNullMessage_ShouldUseTheDefaultAndKeepTheCallerName()
    {
        // Arrange.
        var source = typeof(MemoryStream);
        var target = typeof(Stream);

        // Act.
        var assignment = Assert.Throws<ArgumentException>(nameof(source), () => source.ThrowIfIsAssignableTo(target, null));
        var disposal = Assert.Throws<ArgumentException>(nameof(source), () => source.ThrowIfAnyDisposable(null));

        // Assert.
        Assert.Contains($"'{source}' must not be assignable to '{target}'", assignment.Message);
        Assert.Contains($"'{source}' must not be assignable to '{typeof(IDisposable)}'", disposal.Message);
        Assert.Same(source, source.ThrowIfIsNotAssignableTo(target, errorMessage: null));
    }

    [Fact]
    public void DisposalGuards_WithOneInterface_ShouldDistinguishTheTwoFormsOfDisposal()
    {
        var syncOnly = typeof(CancellationTokenSource);
        var asyncOnly = typeof(IAsyncEnumerator<int>);

        Assert.Same(syncOnly, syncOnly.ThrowIfAsyncDisposable());
        Assert.Same(asyncOnly, asyncOnly.ThrowIfDisposable());
        Assert.Throws<ArgumentException>(nameof(asyncOnly), () => asyncOnly.ThrowIfAsyncDisposable());
        Assert.Throws<ArgumentException>(nameof(syncOnly), () => syncOnly.ThrowIfAnyDisposable());
        Assert.Throws<ArgumentException>(nameof(asyncOnly), () => asyncOnly.ThrowIfAnyDisposable());
    }

    [Fact]
    public void DisposalGuards_WithBothInterfacesOrNeither_ShouldAgree()
    {
        var both = typeof(MemoryStream);
        var neither = typeof(string);

        Assert.Throws<ArgumentException>(nameof(both), () => both.ThrowIfDisposable());
        Assert.Throws<ArgumentException>(nameof(both), () => both.ThrowIfAsyncDisposable());
        Assert.Throws<ArgumentException>(nameof(both), () => both.ThrowIfAnyDisposable());
        Assert.Same(neither, neither.ThrowIfAnyDisposable());
    }

    [Fact]
    public void DisposalGuards_WithCustomMessage_ShouldKeepTheMessageAndName()
    {
        const string message = "Invalid resource.";
        const string label = "resource";
        var syncOnly = typeof(CancellationTokenSource);
        var asyncOnly = typeof(IAsyncDisposable);

        var sync = Assert.Throws<ArgumentException>(
            nameof(syncOnly),
            () => syncOnly.ThrowIfDisposable(message)
        );
        var asyncError = Assert.Throws<ArgumentException>(
            nameof(asyncOnly),
            () => asyncOnly.ThrowIfAsyncDisposable(message)
        );
        var either = Assert.Throws<ArgumentException>(
            label,
            () => asyncOnly.ThrowIfAnyDisposable(message, label)
        );

        Assert.StartsWith(message, sync.Message);
        Assert.StartsWith(message, asyncError.Message);
        Assert.StartsWith(message, either.Message);
        var noName = Assert.Throws<ArgumentException>(null, () => syncOnly.ThrowIfAnyDisposable(message, null));
        Assert.Equal(message, noName.Message);
        Assert.Same(syncOnly, syncOnly.ThrowIfAsyncDisposable(message));
        Assert.Same(asyncOnly, asyncOnly.ThrowIfDisposable(message));
    }
}
