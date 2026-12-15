using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Acolyte.Threading.Tasks;
using Xunit;

namespace Acolyte.Tests.Threading.Tasks
{
    public sealed class WhenAllResultsOrExceptionsTests
    {
        public WhenAllResultsOrExceptionsTests()
        {
        }

        #region WhenAllResultsOrExceptions Tests

        [Fact]
        public async Task WhenAllResultsOrExceptions_WithValues_KeepsMixedResultsInInputOrder()
        {
            // Arrange.
            const int firstValue = 17;
            const int lastValue = 42;
            var first = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
            var failure = new FormatException();
            using var cancellation = new CancellationTokenSource();
            cancellation.Cancel();
            var tasks = new[]
            {
                first.Task,
                Task.FromException<int>(failure),
                Task.FromCanceled<int>(cancellation.Token),
                Task.FromResult(lastValue),
            };

            // Act.
            var pending = TaskHelper.WhenAllResultsOrExceptions(tasks);
            var enumerable = TaskHelper.WhenAllResultsOrExceptions((IEnumerable<Task<int>>) tasks);
            first.SetResult(firstValue);

            // Assert.
            foreach (var results in await Task.WhenAll(pending, enumerable))
            {
                Assert.Collection(
                    results,
                    result => Assert.Equal(firstValue, result.Ok),
                    result => Assert.Same(failure, result.Error),
                    result => AssertCancellation(cancellation.Token, result.Error),
                    result => Assert.Equal(lastValue, result.Ok)
                );
            }
        }

        [Fact]
        public async Task WhenAllResultsOrExceptions_WithoutValues_KeepsMixedResultsInInputOrder()
        {
            // Arrange.
            var failure = new FormatException();
            using var cancellation = new CancellationTokenSource();
            cancellation.Cancel();
            var tasks = new[]
            {
                Task.FromCanceled(cancellation.Token),
                Task.CompletedTask,
                Task.FromException(failure),
            };

            // Act.
            var array = TaskHelper.WhenAllResultsOrExceptions(tasks);
            var enumerable = TaskHelper.WhenAllResultsOrExceptions((IEnumerable<Task>) tasks);

            // Assert.
            foreach (var results in await Task.WhenAll(array, enumerable))
            {
                Assert.Collection(
                    results,
                    result => AssertCancellation(cancellation.Token, result.Error),
                    result => Assert.True(result.IsSuccess),
                    result => Assert.Same(failure, result.Error)
                );
            }
        }

        [Fact]
        public async Task WhenAllResultsOrExceptions_WithNullTasks_ThrowsArgumentNullException()
        {
            // Arrange.
            var calls = new List<Func<Task>>
            {
                () => TaskHelper.WhenAllResultsOrExceptions((Task<int>[]) null!),
                () => TaskHelper.WhenAllResultsOrExceptions((IEnumerable<Task<int>>) null!),
                () => TaskHelper.WhenAllResultsOrExceptions((Task[]) null!),
                () => TaskHelper.WhenAllResultsOrExceptions((IEnumerable<Task>) null!),
            };

            // Act & Assert.
            foreach (var call in calls)
            {
                await Assert.ThrowsAsync<ArgumentNullException>("tasks", call);
            }
        }

        #endregion

        #region Helper Methods

        private static void AssertCancellation(CancellationToken expected, Exception? error)
        {
            var cancellation = Assert.IsAssignableFrom<OperationCanceledException>(error);
            Assert.Equal(expected, cancellation.CancellationToken);
        }

        #endregion
    }
}
