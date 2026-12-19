using System;
using Acolyte.Assertions;
using Xunit;

namespace Acolyte.Tests.Assertions;

public sealed class UriThrowExtensionsTests
{
    public UriThrowExtensionsTests()
    {
    }

    [Fact]
    public void UriGuards_ForAbsoluteUriWithoutHost_ShouldUseTheUriKind()
    {
        // Arrange.
        var identifier = new Uri("urn:example:record", UriKind.Absolute);

        // Act & Assert.
        Assert.Same(identifier, identifier.ThrowIfNotAbsolute());
        Assert.Throws<ArgumentException>(nameof(identifier), () => identifier.ThrowIfNotRelative());
        Assert.Throws<ArgumentException>("path", () => identifier.ThrowIfNotRelative("path"));
    }

    [Fact]
    public void UriGuards_ForRelativePath_ShouldKeepTheOriginalUri()
    {
        // Arrange.
        var path = new Uri("../items?q=1", UriKind.Relative);

        // Act & Assert.
        Assert.Same(path, path.ThrowIfNotRelative());
        Assert.Throws<ArgumentException>(nameof(path), () => path.ThrowIfNotAbsolute());
        Assert.Throws<ArgumentException>(null, () => path.ThrowIfNotAbsolute(null));
    }

    [Fact]
    public void UriGuards_ForNullInput_ShouldReportTheCallerOrExplicitName()
    {
        // Arrange.
        Uri?[] links = [null];

        // Act & Assert.
        Assert.Throws<ArgumentNullException>("links[0]", () => links[0].ThrowIfNotAbsolute());
        Assert.Throws<ArgumentNullException>("target", () => links[0].ThrowIfNotRelative("target"));
        Assert.Throws<ArgumentNullException>(null, () => links[0].ThrowIfNotRelative(null));
    }
}
