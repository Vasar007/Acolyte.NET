using System.Threading;
using Acolyte.Linq;

namespace Acolyte.Threading;

/// <summary>
/// Contains additional logic to work with <see cref="Thread" /> class.
/// </summary>
public static class ThreadHelper
{
    /// <summary>
    /// Creates message with information about current thread with specified data.
    /// </summary>
    /// <param name="outputObjects">
    /// Additional objects to append to message. If it is <see langword="null" /> or empty, the message has only
    /// the thread identifier.
    /// </param>
    /// <returns>Message about current thread with specified data in message.</returns>
    public static string GetThreadInfoWithParams(params object[] outputObjects)
    {
        string message = outputObjects.IsNullOrEmpty()
                         ? string.Empty
                         : ", params: " + string.Join(", ", outputObjects);

        return $"On thread {Thread.CurrentThread.ManagedThreadId.ToString()}{message}";
    }
}
