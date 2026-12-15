using System;
using System.Threading;
using System.Threading.Tasks;
using Acolyte.Assertions;

namespace Acolyte.Threading.Tasks.Extensions
{
    /// <summary>
    /// Schedules synchronous and asynchronous delegates on a specified task scheduler.
    /// </summary>
    public static class StartNewTaskExtensions
    {
        #region Start New For Action

        /// <summary>
        /// Schedules an action and hides the scheduler from nested tasks.
        /// </summary>
        /// <param name="action">The action to run.</param>
        /// <param name="taskScheduler">The scheduler that runs the delegate.</param>
        /// <returns>A task that represents the scheduled action.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="action" /> is <see langword="null" />. -or-
        /// <paramref name="taskScheduler" /> is <see langword="null" />.
        /// </exception>
        public static Task StartNew(
            this Action action,
            TaskScheduler taskScheduler)
        {
            return StartNew(
                action, taskScheduler, TaskCreationOptions.HideScheduler, CancellationToken.None
            );
        }

        /// <summary>
        /// Schedules an action and hides the scheduler from nested tasks.
        /// </summary>
        /// <param name="action">The action to run.</param>
        /// <param name="taskScheduler">The scheduler that runs the delegate.</param>
        /// <param name="token">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>A task that represents the scheduled action.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="action" /> is <see langword="null" />. -or-
        /// <paramref name="taskScheduler" /> is <see langword="null" />.
        /// </exception>
        public static Task StartNew(
            this Action action,
            TaskScheduler taskScheduler,
            CancellationToken token)
        {
            return StartNew(action, taskScheduler, TaskCreationOptions.HideScheduler, token);
        }

        /// <summary>
        /// Schedules an action with the specified task creation options.
        /// </summary>
        /// <param name="action">The action to run.</param>
        /// <param name="taskScheduler">The scheduler that runs the delegate.</param>
        /// <param name="creationOptions">Options for the task that invokes the delegate.</param>
        /// <returns>A task that represents the scheduled action.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="action" /> is <see langword="null" />. -or-
        /// <paramref name="taskScheduler" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="creationOptions" /> contains an invalid combination of options.
        /// </exception>
        public static Task StartNew(
            this Action action,
            TaskScheduler taskScheduler,
            TaskCreationOptions creationOptions)
        {
            return StartNew(action, taskScheduler, creationOptions, CancellationToken.None);
        }

        /// <summary>
        /// Schedules an action with the specified task creation options.
        /// </summary>
        /// <param name="action">The action to run.</param>
        /// <param name="taskScheduler">The scheduler that runs the delegate.</param>
        /// <param name="creationOptions">Options for the task that invokes the delegate.</param>
        /// <param name="token">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>A task that represents the scheduled action.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="action" /> is <see langword="null" />. -or-
        /// <paramref name="taskScheduler" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="creationOptions" /> contains an invalid combination of options.
        /// </exception>
        public static Task StartNew(
            this Action action,
            TaskScheduler taskScheduler,
            TaskCreationOptions creationOptions,
            CancellationToken token)
        {
            action.ThrowIfNull(nameof(action));
            taskScheduler.ThrowIfNull(nameof(taskScheduler));

            // Check that TaskCreationOptions value is not out of range
            // is provided by Task.Factory.StartNew method.
            return Task.Factory.StartNew(action, token, creationOptions, taskScheduler);
        }

        #endregion

        #region Start New For Func<TResult>

        /// <summary>
        /// Schedules a function and hides the scheduler from nested tasks.
        /// </summary>
        /// <typeparam name="TResult">The type of result that the function produces.</typeparam>
        /// <param name="function">The function that computes the result.</param>
        /// <param name="taskScheduler">The scheduler that runs the delegate.</param>
        /// <returns>A task that returns the result of the function.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="function" /> is <see langword="null" />. -or-
        /// <paramref name="taskScheduler" /> is <see langword="null" />.
        /// </exception>
        public static Task<TResult> StartNew<TResult>(
            this Func<TResult> function,
            TaskScheduler taskScheduler)
        {
            return StartNew(
                function, taskScheduler, TaskCreationOptions.HideScheduler, CancellationToken.None
            );
        }

        /// <summary>
        /// Schedules a function and hides the scheduler from nested tasks.
        /// </summary>
        /// <typeparam name="TResult">The type of result that the function produces.</typeparam>
        /// <param name="function">The function that computes the result.</param>
        /// <param name="taskScheduler">The scheduler that runs the delegate.</param>
        /// <param name="token">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>A task that returns the result of the function.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="function" /> is <see langword="null" />. -or-
        /// <paramref name="taskScheduler" /> is <see langword="null" />.
        /// </exception>
        public static Task<TResult> StartNew<TResult>(
            this Func<TResult> function,
            TaskScheduler taskScheduler,
            CancellationToken token)
        {
            return StartNew(function, taskScheduler, TaskCreationOptions.HideScheduler, token);
        }

        /// <summary>
        /// Schedules a function with the specified task creation options.
        /// </summary>
        /// <typeparam name="TResult">The type of result that the function produces.</typeparam>
        /// <param name="function">The function that computes the result.</param>
        /// <param name="taskScheduler">The scheduler that runs the delegate.</param>
        /// <param name="creationOptions">Options for the task that invokes the delegate.</param>
        /// <returns>A task that returns the result of the function.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="function" /> is <see langword="null" />. -or-
        /// <paramref name="taskScheduler" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="creationOptions" /> contains an invalid combination of options.
        /// </exception>
        public static Task<TResult> StartNew<TResult>(
            this Func<TResult> function,
            TaskScheduler taskScheduler,
            TaskCreationOptions creationOptions)
        {
            return StartNew(function, taskScheduler, creationOptions, CancellationToken.None);
        }

        /// <summary>
        /// Schedules a function with the specified task creation options.
        /// </summary>
        /// <typeparam name="TResult">The type of result that the function produces.</typeparam>
        /// <param name="function">The function that computes the result.</param>
        /// <param name="taskScheduler">The scheduler that runs the delegate.</param>
        /// <param name="creationOptions">Options for the task that invokes the delegate.</param>
        /// <param name="token">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>A task that returns the result of the function.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="function" /> is <see langword="null" />. -or-
        /// <paramref name="taskScheduler" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="creationOptions" /> contains an invalid combination of options.
        /// </exception>
        public static Task<TResult> StartNew<TResult>(
            this Func<TResult> function,
            TaskScheduler taskScheduler,
            TaskCreationOptions creationOptions,
            CancellationToken token)
        {
            function.ThrowIfNull(nameof(function));
            taskScheduler.ThrowIfNull(nameof(taskScheduler));

            // Check that TaskCreationOptions value is not out of range
            // is provided by Task.Factory.StartNew method.
            return Task.Factory.StartNew(function, token, creationOptions, taskScheduler);
        }

        #endregion

        #region Start New For Func<Task>

        /// <summary>
        /// Schedules an asynchronous function and hides the scheduler from nested tasks.
        /// </summary>
        /// <param name="function">The function that starts the asynchronous operation.</param>
        /// <param name="taskScheduler">The scheduler that runs the delegate.</param>
        /// <returns>A task that follows the inner task through completion.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="function" /> is <see langword="null" />. -or-
        /// <paramref name="taskScheduler" /> is <see langword="null" />.
        /// </exception>
        public static Task StartNew(
            this Func<Task> function,
            TaskScheduler taskScheduler)
        {
            return StartNew(
                function, taskScheduler, TaskCreationOptions.HideScheduler, CancellationToken.None
            );
        }

        /// <summary>
        /// Schedules an asynchronous function and hides the scheduler from nested tasks.
        /// </summary>
        /// <param name="function">The function that starts the asynchronous operation.</param>
        /// <param name="taskScheduler">The scheduler that runs the delegate.</param>
        /// <param name="token">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>A task that follows the inner task through completion.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="function" /> is <see langword="null" />. -or-
        /// <paramref name="taskScheduler" /> is <see langword="null" />.
        /// </exception>
        public static Task StartNew(
            this Func<Task> function,
            TaskScheduler taskScheduler,
            CancellationToken token)
        {
            return StartNew(function, taskScheduler, TaskCreationOptions.HideScheduler, token);
        }

        /// <summary>
        /// Schedules an asynchronous function with the specified task creation options.
        /// </summary>
        /// <param name="function">The function that starts the asynchronous operation.</param>
        /// <param name="taskScheduler">The scheduler that runs the delegate.</param>
        /// <param name="creationOptions">Options for the task that invokes the delegate.</param>
        /// <returns>A task that follows the inner task through completion.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="function" /> is <see langword="null" />. -or-
        /// <paramref name="taskScheduler" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="creationOptions" /> contains an invalid combination of options.
        /// </exception>
        public static Task StartNew(
            this Func<Task> function,
            TaskScheduler taskScheduler,
            TaskCreationOptions creationOptions)
        {
            return StartNew(function, taskScheduler, creationOptions, CancellationToken.None);
        }

        /// <summary>
        /// Schedules an asynchronous function with the specified task creation options.
        /// </summary>
        /// <param name="function">The function that starts the asynchronous operation.</param>
        /// <param name="taskScheduler">The scheduler that runs the delegate.</param>
        /// <param name="creationOptions">Options for the task that invokes the delegate.</param>
        /// <param name="token">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>A task that follows the inner task through completion.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="function" /> is <see langword="null" />. -or-
        /// <paramref name="taskScheduler" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="creationOptions" /> contains an invalid combination of options.
        /// </exception>
        public static Task StartNew(
            this Func<Task> function,
            TaskScheduler taskScheduler,
            TaskCreationOptions creationOptions,
            CancellationToken token)
        {
            function.ThrowIfNull(nameof(function));
            taskScheduler.ThrowIfNull(nameof(taskScheduler));

            // Check that TaskCreationOptions value is not out of range
            // is provided by Task.Factory.StartNew method.
            return Task.Factory.StartNew(function, token, creationOptions, taskScheduler).Unwrap();
        }

        #endregion

        #region Start New For Func<Task<TResult>>

        /// <summary>
        /// Schedules an asynchronous function and hides the scheduler from nested tasks.
        /// </summary>
        /// <typeparam name="TResult">The type of result that the function produces.</typeparam>
        /// <param name="function">The function that starts the asynchronous operation.</param>
        /// <param name="taskScheduler">The scheduler that runs the delegate.</param>
        /// <returns>A task that follows the inner task and returns its result.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="function" /> is <see langword="null" />. -or-
        /// <paramref name="taskScheduler" /> is <see langword="null" />.
        /// </exception>
        public static Task<TResult> StartNew<TResult>(
            this Func<Task<TResult>> function,
            TaskScheduler taskScheduler)
        {
            return StartNew(
                function, taskScheduler, TaskCreationOptions.HideScheduler, CancellationToken.None
            );
        }

        /// <summary>
        /// Schedules an asynchronous function and hides the scheduler from nested tasks.
        /// </summary>
        /// <typeparam name="TResult">The type of result that the function produces.</typeparam>
        /// <param name="function">The function that starts the asynchronous operation.</param>
        /// <param name="taskScheduler">The scheduler that runs the delegate.</param>
        /// <param name="token">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>A task that follows the inner task and returns its result.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="function" /> is <see langword="null" />. -or-
        /// <paramref name="taskScheduler" /> is <see langword="null" />.
        /// </exception>
        public static Task<TResult> StartNew<TResult>(
            this Func<Task<TResult>> function,
            TaskScheduler taskScheduler,
            CancellationToken token)
        {
            return StartNew(function, taskScheduler, TaskCreationOptions.HideScheduler, token);
        }

        /// <summary>
        /// Schedules an asynchronous function with the specified task creation options.
        /// </summary>
        /// <typeparam name="TResult">The type of result that the function produces.</typeparam>
        /// <param name="function">The function that starts the asynchronous operation.</param>
        /// <param name="taskScheduler">The scheduler that runs the delegate.</param>
        /// <param name="creationOptions">Options for the task that invokes the delegate.</param>
        /// <returns>A task that follows the inner task and returns its result.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="function" /> is <see langword="null" />. -or-
        /// <paramref name="taskScheduler" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="creationOptions" /> contains an invalid combination of options.
        /// </exception>
        public static Task<TResult> StartNew<TResult>(
            this Func<Task<TResult>> function,
            TaskScheduler taskScheduler,
            TaskCreationOptions creationOptions)
        {
            return StartNew(function, taskScheduler, creationOptions, CancellationToken.None);
        }

        /// <summary>
        /// Schedules an asynchronous function with the specified task creation options.
        /// </summary>
        /// <typeparam name="TResult">The type of result that the function produces.</typeparam>
        /// <param name="function">The function that starts the asynchronous operation.</param>
        /// <param name="taskScheduler">The scheduler that runs the delegate.</param>
        /// <param name="creationOptions">Options for the task that invokes the delegate.</param>
        /// <param name="token">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>A task that follows the inner task and returns its result.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="function" /> is <see langword="null" />. -or-
        /// <paramref name="taskScheduler" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="creationOptions" /> contains an invalid combination of options.
        /// </exception>
        public static Task<TResult> StartNew<TResult>(
            this Func<Task<TResult>> function,
            TaskScheduler taskScheduler,
            TaskCreationOptions creationOptions,
            CancellationToken token)
        {
            function.ThrowIfNull(nameof(function));
            taskScheduler.ThrowIfNull(nameof(taskScheduler));

            // Check that TaskCreationOptions value is not out of range
            // is provided by Task.Factory.StartNew method.
            return Task.Factory.StartNew(function, token, creationOptions, taskScheduler).Unwrap();
        }

        #endregion
    }
}
