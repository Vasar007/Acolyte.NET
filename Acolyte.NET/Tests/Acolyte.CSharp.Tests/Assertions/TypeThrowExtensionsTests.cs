using System;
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

        Assert.Throws<ArgumentException>(label, () => source.ThrowIfDisposable(label));
    }

    [Fact]
    public void ThrowIfDisposable_ForUnrelatedInterface_ShouldReturnTheInput()
    {
        var source = typeof(IAsyncDisposable);

        Assert.Same(source, source.ThrowIfDisposable());
    }
}
