using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Acolyte.Common;
using Acolyte.Threading.Tasks;
using Xunit;
using static Acolyte.Tests.Threading.Tasks.TaskAssertions;

namespace Acolyte.Tests.Threading.Tasks
{
    public sealed class WhenAllResultsOrExceptionsTests
    {
        public WhenAllResultsOrExceptionsTests()
        {
        }

        #region WhenAllResultsOrExceptions Tests

        [Theory]
        [ClassData(typeof(TaskCollectionCases))]
        public async Task WhenAllResultsOrExceptions_WithValues_KeepsMixedResultsInInputOrder(TaskCollection input)
        {
            // Arrange.
            const int firstValue = 17;
            const int lastValue = 42;
            var first = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
            var failure = new FormatException();
            using var cancellation = new CancellationTokenSource();
            cancellation.Cancel();
            var token = cancellation.Token;
            var tasks = new[]
            {
                first.Task,
                Task.FromException<int>(failure),
                Task.FromCanceled<int>(token),
                Task.FromResult(lastValue),
            };

            // Act.
            Task<Result<int, Exception>[]> pending = null!;
            try
            {
                await RunOnWorkerAsync(() => pending = CollectValues(input, tasks));
                Assert.False(pending.IsCompleted);
            }
            finally
            {
                first.SetResult(firstValue);
            }

            // Assert.
            await AssertCompletesAsync(pending, $"WhenAllResultsOrExceptions<int> with {input}");
            Assert.Collection(
                await pending,
                result => Assert.Equal(firstValue, result.Ok),
                result => Assert.Same(failure, result.Error),
                result => AssertCancellation(token, result.Error),
                result => Assert.Equal(lastValue, result.Ok)
            );
        }

        [Theory]
        [ClassData(typeof(TaskCollectionCases))]
        public async Task WhenAllResultsOrExceptions_WithoutValues_KeepsMixedResultsInInputOrder(TaskCollection input)
        {
            // Arrange.
            var failure = new FormatException();
            using var cancellation = new CancellationTokenSource();
            cancellation.Cancel();
            var token = cancellation.Token;
            var tasks = new[]
            {
                Task.FromCanceled(token),
                Task.CompletedTask,
                Task.FromException(failure),
            };

            // Act.
            var pending = CollectTasks(input, tasks);

            // Assert.
            await AssertCompletesAsync(pending, $"WhenAllResultsOrExceptions with {input}");
            Assert.Collection(
                await pending,
                result => AssertCancellation(token, result.Error),
                result => Assert.True(result.IsSuccess),
                result => Assert.Same(failure, result.Error)
            );
        }

        [Theory]
        [ClassData(typeof(TaskCollectionCases))]
        public async Task WhenAllResultsOrExceptions_NullTasksWithValues_RejectsTasks(TaskCollection input)
        {
            // Arrange.
            var collect = () => CollectValues(input, null!);

            // Act & Assert.
            await AssertRejectsNullAsync("tasks", collect);
        }

        [Theory]
        [ClassData(typeof(TaskCollectionCases))]
        public async Task WhenAllResultsOrExceptions_NullTasksWithoutValues_RejectsTasks(TaskCollection input)
        {
            // Arrange.
            var collect = () => CollectTasks(input, null!);

            // Act & Assert.
            await AssertRejectsNullAsync("tasks", collect);
        }

        #endregion

        #region Helper Methods

        private static Task<Result<int, Exception>[]> CollectValues(TaskCollection input, Task<int>[] tasks)
        {
            return input == TaskCollection.Array
                ? TaskHelper.WhenAllResultsOrExceptions(tasks)
                : TaskHelper.WhenAllResultsOrExceptions((IEnumerable<Task<int>>) tasks);
        }

        private static Task<Result<NoneResult, Exception>[]> CollectTasks(TaskCollection input, Task[] tasks)
        {
            return input == TaskCollection.Array
                ? TaskHelper.WhenAllResultsOrExceptions(tasks)
                : TaskHelper.WhenAllResultsOrExceptions((IEnumerable<Task>) tasks);
        }

        private static void AssertCancellation(CancellationToken expected, Exception? error)
        {
            var cancellation = Assert.IsAssignableFrom<OperationCanceledException>(error);
            Assert.Equal(expected, cancellation.CancellationToken);
        }

        #endregion
    }
}
