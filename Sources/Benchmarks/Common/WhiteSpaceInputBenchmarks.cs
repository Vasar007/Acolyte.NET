using System;
using Acolyte.Common;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks.Common;

[MemoryDiagnoser]
public class WhiteSpaceInputBenchmarks
{
    private readonly string _label = "build 42 ready";
    private readonly string _code = "AB123456";
    private readonly string _mixed = "  build\t42\r\nready ";
    private readonly string _blank = new(' ', 1024);

    [GlobalSetup]
    public void Setup()
    {
        if (CleanLabel() != _label || CleanCode() != _code || MixedLabel() != _label ||
            MixedCode() != "build42ready" || BlankLabel().Length != 0)
        {
            throw new InvalidOperationException("Unexpected white space input result.");
        }
    }

    [Benchmark]
    public string CleanLabel() => _label.CollapseWhiteSpace();

    [Benchmark]
    public string CleanCode() => _code.RemoveWhiteSpace();

    [Benchmark]
    public string MixedLabel() => _mixed.CollapseWhiteSpace();

    [Benchmark]
    public string MixedCode() => _mixed.RemoveWhiteSpace();

    [Benchmark]
    public string BlankLabel() => _blank.CollapseWhiteSpace();
}
