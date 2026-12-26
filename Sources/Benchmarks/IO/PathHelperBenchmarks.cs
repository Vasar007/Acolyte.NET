using System;
using System.IO;
using Acolyte.IO;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks.IO;

[MemoryDiagnoser]
public class PathHelperBenchmarks
{
    private readonly string _directory = Path.Join("data", "logs", "archive") + "//";
    private readonly string _name = "report.txt";

    [GlobalSetup]
    public void Setup()
    {
        if (DirectoryParent() != "logs" || MissingParent() != null)
        {
            throw new InvalidOperationException("Unexpected path helper result.");
        }
    }

    [Benchmark]
    public string? DirectoryParent() => PathHelper.GetParentDirectoryName(_directory);

    [Benchmark]
    public string? MissingParent() => PathHelper.GetParentDirectoryName(_name);
}
