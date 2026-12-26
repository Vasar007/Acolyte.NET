using System;
using Acolyte.Common;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks.Common;

[MemoryDiagnoser]
public class WhiteSpaceBenchmarks
{
    private readonly string _label = "  job\t42\r\nstatus:  complete ";

    [GlobalSetup]
    public void Setup()
    {
        const string expected = "job 42 status: complete";
        if (SplitAndJoin() != expected || Collapse() != expected)
        {
            throw new InvalidOperationException("Unexpected result.");
        }
    }

    [Benchmark(Baseline = true)]
    public string SplitAndJoin() =>
        string.Join(' ', _label.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    [Benchmark]
    public string Collapse() => _label.CollapseWhiteSpace();
}
