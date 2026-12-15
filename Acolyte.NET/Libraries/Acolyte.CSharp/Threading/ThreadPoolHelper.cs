using System.Threading;

namespace Acolyte.Threading
{
    /// <summary>
    /// Contains additional logic to work with <see cref="ThreadPool" /> class.
    /// </summary>
    public static class ThreadPoolHelper
    {
        /// <summary>
        /// Estimates the number of thread pool workers in use.
        /// </summary>
        /// <returns>The maximum worker count minus the available worker count, excluding I/O completion threads.</returns>
        public static int GetThreadPoolThreadsInUse()
        {
            ThreadPool.GetMaxThreads(out int max, out int _);
            ThreadPool.GetAvailableThreads(out int available, out int _);
            int running = max - available;
            return running;
        }
    }
}
