using System;
using System.Collections.Generic;
using Acolyte.Common;
using Xunit;

namespace Acolyte.Tests.Common
{
    public sealed class ResultMatchTests
    {
        public ResultMatchTests()
        {
        }

        #region Match Tests

        [Fact]
        public void Match_WithSuccess_ReturnsOnlyTheOkFunctionResult()
        {
            // Arrange.
            Result<int, Exception> result = Result.Ok(21);
            int calls = 0;

            // Act.
            int actual = result.Match(
                value =>
                {
                    ++calls;
                    return value * 2;
                },
                _ => throw new InvalidOperationException()
            );

            // Assert.
            Assert.Equal(42, actual);
            Assert.Equal(1, calls);
        }

        [Fact]
        public void Match_WithError_ReturnsOnlyTheErrorFunctionResult()
        {
            // Arrange.
            var failure = new FormatException();
            Result<int, Exception> result = Result.Error<Exception>(failure);
            int calls = 0;

            // Act.
            Exception? actual = result.Match(
                _ => throw new InvalidOperationException(),
                error =>
                {
                    ++calls;
                    return error;
                }
            );

            // Assert.
            Assert.Same(failure, actual);
            Assert.Equal(1, calls);
        }

        [Fact]
        public void Match_WithSuccess_CallsOnlyTheOkActionOnce()
        {
            // Arrange.
            const int input = 17;
            Result<int, Exception> result = Result.Ok(input);
            var values = new List<int>();

            // Act.
            result.Match(values.Add, _ => throw new InvalidOperationException());

            // Assert.
            Assert.Equal(input, Assert.Single(values));
        }

        [Fact]
        public void Match_WithError_CallsOnlyTheErrorActionOnce()
        {
            // Arrange.
            var failure = new FormatException();
            Result<int, Exception> result = Result.Error<Exception>(failure);
            var errors = new List<Exception?>();

            // Act.
            result.Match(_ => throw new InvalidOperationException(), errors.Add);

            // Assert.
            Assert.Same(failure, Assert.Single(errors));
        }

        #endregion
    }
}
