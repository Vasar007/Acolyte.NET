using System;
using System.IO;
using Acolyte.IO;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks.IO;

[MemoryDiagnoser]
public class ParentNameBenchmarks
{
    private const string Parent = "logs";
    private readonly string _file = Path.Combine("data", Parent, "report.txt");

    [GlobalSetup]
    public void Setup()
    {
        if (Direct() != Parent || ParentName() != Parent)
        {
            throw new InvalidOperationException("Unexpected result.");
        }
    }

    [Benchmark(Baseline = true)]
    public string? Direct() => Path.GetFileName(Path.GetDirectoryName(_file));

    [Benchmark]
    public string? ParentName() => PathHelper.GetParentDirectoryName(_file);
}
