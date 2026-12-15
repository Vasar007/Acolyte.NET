using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Acolyte.Common;

namespace Acolyte.Threading.Tasks
{
    /// <summary>
    /// Contains common logic to work with tasks.
    /// </summary>
    public static class TaskHelper
    {
        #region When All Results Or Exceptions

        /// <summary>
        /// Waits for all tasks and records failures and cancellations as individual outcomes.
        /// </summary>
        /// <typeparam name="TResult">The type of the task result.</typeparam>
        /// <param name="tasks">The array of tasks to observe.</param>
        /// <returns>A task that returns one result or exception per input, in input order.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="tasks" /> or one of its elements is <see langword="null" />.
        /// </exception>
        public static Task<Result<TResult, Exception>[]> WhenAllResultsOrExceptions<TResult>(
            params Task<TResult>[] tasks)
        {
            return tasks.WhenAllResultsOrExceptions();
        }

        /// <summary>
        /// Waits for all tasks and records failures and cancellations as individual outcomes.
        /// </summary>
        /// <typeparam name="TResult">The type of the task result.</typeparam>
        /// <param name="tasks">The sequence of tasks to observe.</param>
        /// <returns>A task that returns one result or exception per input, in input order.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="tasks" /> or one of its elements is <see langword="null" />.
        /// </exception>
        public static Task<Result<TResult, Exception>[]> WhenAllResultsOrExceptions<TResult>(
            IEnumerable<Task<TResult>> tasks)
        {
            return tasks.WhenAllResultsOrExceptions();
        }

        /// <summary>
        /// Waits for all tasks and records failures and cancellations as individual outcomes.
        /// </summary>
        /// <param name="tasks">The array of tasks to observe.</param>
        /// <returns>A task that returns one success marker or exception per input, in input order.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="tasks" /> or one of its elements is <see langword="null" />.
        /// </exception>
        public static Task<Result<NoneResult, Exception>[]> WhenAllResultsOrExceptions(
            params Task[] tasks)
        {
            return tasks.WhenAllResultsOrExceptions();
        }

        /// <summary>
        /// Waits for all tasks and records failures and cancellations as individual outcomes.
        /// </summary>
        /// <param name="tasks">The sequence of tasks to observe.</param>
        /// <returns>A task that returns one success marker or exception per input, in input order.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="tasks" /> or one of its elements is <see langword="null" />.
        /// </exception>
        public static Task<Result<NoneResult, Exception>[]> WhenAllResultsOrExceptions(
            IEnumerable<Task> tasks)
        {
            return tasks.WhenAllResultsOrExceptions();
        }

        #endregion
    }
}
