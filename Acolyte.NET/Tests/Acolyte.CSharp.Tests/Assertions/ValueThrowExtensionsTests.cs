using System;
using Acolyte.Assertions;
using Xunit;

namespace Acolyte.Tests.Assertions;

public sealed class ValueThrowExtensionsTests
{
    public ValueThrowExtensionsTests()
    {
    }

    [Fact]
    public void ThrowIfNull_WithValue_ShouldUnwrapTheNullableInput()
    {
        // Arrange.
        const int expected = 7;
        int? count = expected;

        // Act.
        int result = count.ThrowIfNull();

        // Assert.
        Assert.Equal(expected, result);
    }

    [Fact]
    public void ThrowIfNull_WithoutValue_ShouldReportTheCallerOrExplicitName()
    {
        // Arrange.
        DateTime?[] dates = [null];

        // Act & Assert.
        Assert.Throws<ArgumentNullException>("dates[0]", () => dates[0].ThrowIfNull());
        Assert.Throws<ArgumentNullException>("start", () => dates[0].ThrowIfNull("start"));
        Assert.Throws<ArgumentNullException>(null, () => dates[0].ThrowIfNull(null));
    }

    [Fact]
    public void ThrowIfEmpty_WithNullName_ShouldKeepTheOriginalOverload()
    {
        Assert.Throws<ArgumentOutOfRangeException>(null, () => Guid.Empty.ThrowIfEmpty(null));
    }

    [Fact]
    public void ThrowIfEmpty_WithFactory_ShouldCreateTheExceptionOnlyOnFailure()
    {
        // Arrange.
        var id = Guid.NewGuid();
        var expected = new InvalidOperationException();
        int calls = 0;
        InvalidOperationException CreateError()
        {
            ++calls;
            return expected;
        }

        // Act & Assert.
        Assert.Equal(id, id.ThrowIfEmpty(CreateError));
        Assert.Equal(0, calls);
        Assert.Same(expected, Assert.Throws<InvalidOperationException>(() => Guid.Empty.ThrowIfEmpty(CreateError)));
        Assert.Equal(1, calls);
    }

    [Fact]
    public void ThrowIfEmpty_WithInvalidFactory_ShouldReportTheContractViolation()
    {
        // Simulate callers without nullable analysis.
        Assert.Throws<ArgumentNullException>("exceptionFactory", () => Guid.NewGuid().ThrowIfEmpty<Exception>(null!));
        Assert.Throws<InvalidOperationException>(() => Guid.Empty.ThrowIfEmpty<Exception>(() => null!));
    }

    [Fact]
    public void ThrowIfEmptyWithCustomError_WithValidId_ShouldRequireAMessageAndReturnTheId()
    {
        // Arrange.
        var id = Guid.NewGuid();

        // Act & Assert.
        Assert.Equal(id, id.ThrowIfEmptyWithCustomError("Missing identifier."));
        // Simulate a caller without nullable analysis.
        Assert.Throws<ArgumentNullException>("errorMessage", () => id.ThrowIfEmptyWithCustomError(null!));
    }

    [Fact]
    public void ThrowIfEmptyWithCustomError_ShouldKeepTheMessageAndName()
    {
        // Arrange.
        var id = Guid.Empty;
        const string message = "A record needs an identifier.";

        // Act.
        var error = Assert.Throws<ArgumentOutOfRangeException>(nameof(id), () => id.ThrowIfEmptyWithCustomError(message));

        // Assert.
        Assert.StartsWith(message, error.Message);
        Assert.Equal(id, error.ActualValue);
        Assert.Throws<ArgumentOutOfRangeException>(null, () => id.ThrowIfEmptyWithCustomError(message, null));
    }
}
