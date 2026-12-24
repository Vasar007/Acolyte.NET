using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using Acolyte.Assertions;
using Acolyte.Benchmarks.Assertions;
using Acolyte.Benchmarks.Helpers;
using BenchmarkDotNet.Running;

if (args is ["--first", var shape, var method])
{
    // Load the library and exercise the guard on a different type before starting the timer.
    DayOfWeek.Friday.ThrowIfUndefined();
    switch (shape)
    {
        case nameof(Plain): First<Plain>(method); break;
        case nameof(Independent): First<Independent>(method); break;
        case nameof(Overlap): First<Overlap>(method); break;
        default: throw new ArgumentException("Unknown enum.", nameof(shape));
    }

    return 0;
}

// A failed setup or a filter without a match must fail the build. A list has no summary.
var summaries = BenchmarkSwitcher.FromAssembly(Assembly.GetExecutingAssembly()).Run(args).ToArray();
if (summaries.Length == 0) return args.Contains("--filter") && !args.Contains("--list") ? 1 : 0;

return summaries.All(summary => summary.Reports.Length > 0 && summary.Reports.All(report => report.Success)) ? 0 : 1;

static void First<T>(string method) where T : struct, Enum
{
    var suite = new EnumBenchmarks<T>();
    suite.SetInput();
    Func<T> validate = method switch
    {
        nameof(suite.Guard) => suite.Guard,
        nameof(suite.NoCache) => suite.NoCache,
        nameof(suite.NamedFirst) => suite.NamedFirst,
        nameof(suite.CachedValues) => suite.CachedValues,
        _ => throw new ArgumentException("Unknown method.", nameof(method)),
    };

    long before = GC.GetAllocatedBytesForCurrentThread();
    long start = Stopwatch.GetTimestamp();
    T value = validate();
    long stop = Stopwatch.GetTimestamp();
    long allocated = GC.GetAllocatedBytesForCurrentThread() - before;

    if (Convert.ToByte(value) != 7) throw new InvalidOperationException("Unexpected result.");
    Console.WriteLine($"{typeof(T).Name},{method},{Stopwatch.GetElapsedTime(start, stop).Ticks},{allocated}");
}
