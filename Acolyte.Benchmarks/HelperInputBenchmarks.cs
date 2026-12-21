using System;
using System.IO;
using Acolyte.Basic.Randomness;
using Acolyte.Common;
using Acolyte.IO;
using Acolyte.Numeric;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks;

[MemoryDiagnoser]
public class HelperInputBenchmarks
{
    private readonly ThreadSafeRandom _locked = new(42);
    private readonly TimeSpan _limit = TimeSpan.FromSeconds(1);
    private readonly decimal _fraction = 1.0000000000000000047704895589m;
    private readonly DataSize _size = new(1536);
    private readonly string _label = "build 42 ready";
    private readonly string _code = "AB123456";
    private readonly string _mixed = "  build\t42\r\nready ";
    private readonly string _blank = new(' ', 1024);
    private readonly string _directory = Path.Join("data", "logs", "archive") + "//";
    private readonly string _name = "report.txt";

    [GlobalSetup]
    public void CheckResults()
    {
        TimeSpan shared = SharedDelay();
        TimeSpan locked = LockedDelay();
        if (shared < TimeSpan.Zero || shared >= _limit || locked < TimeSpan.Zero || locked >= _limit ||
            FractionalSize() != 1_152_921_504_606_846_981 || DisplaySize() != 1.5m ||
            CleanLabel() != _label || CleanCode() != _code || MixedLabel() != _label ||
            MixedCode() != "build42ready" || BlankLabel().Length != 0 ||
            DirectoryParent() != "logs" || MissingParent() != null)
        {
            throw new InvalidOperationException("Unexpected helper result.");
        }
    }

    [Benchmark]
    public TimeSpan SharedDelay() => StaticRandom.NextTimeSpan(_limit);

    [Benchmark]
    public TimeSpan LockedDelay() => _locked.NextTimeSpan(_limit);

    [Benchmark]
    public long FractionalSize() => DataSize.From(_fraction, DataSizeUnit.Exbibyte).Bytes;

    [Benchmark]
    public decimal DisplaySize() => _size.ToUnit(DataSizeUnit.Kibibyte);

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

    [Benchmark]
    public string? DirectoryParent() => PathHelper.GetParentDirectoryName(_directory);

    [Benchmark]
    public string? MissingParent() => PathHelper.GetParentDirectoryName(_name);
}
