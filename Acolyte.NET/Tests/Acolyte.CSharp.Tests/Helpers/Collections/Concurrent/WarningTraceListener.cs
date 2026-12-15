using System;
using System.Diagnostics;
using System.Text;
using System.Threading;

namespace Acolyte.Tests.Helpers.Collections.Concurrent
{
    internal sealed class WarningTraceListener : TraceListener
    {
        private readonly Thread _caller = Thread.CurrentThread;
        private readonly StringBuilder _warnings = new StringBuilder();

        private WarningTraceListener()
        {
        }

        public static T Capture<T>(Func<T> operation, out string warnings)
        {
            using var listener = new WarningTraceListener();
            var listeners = Trace.Listeners;
            try
            {
                listeners.Add(listener);
                T result = operation();
                warnings = listener._warnings.ToString();
                return result;
            }
            finally
            {
                listeners.Remove(listener);
            }
        }

        public override void TraceEvent(
            TraceEventCache? eventCache, string source, TraceEventType eventType, int id, string? message)
        {
            // The dictionary reports collisions on the calling thread.
            if (Thread.CurrentThread == _caller && eventType == TraceEventType.Warning)
            {
                _warnings.AppendLine(message);
            }
        }

        public override void Write(string? message)
        {
        }

        public override void WriteLine(string? message)
        {
        }
    }
}
