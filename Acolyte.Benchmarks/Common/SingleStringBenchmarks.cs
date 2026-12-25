using System;
using System.Linq;
using Acolyte.Linq;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks.Common;

[MemoryDiagnoser]
public class SingleStringBenchmarks
{
    private const string Empty = "none";
    private string[] _items = null!;
    private int[] _numbers = null!;

    [Params(0, 1, 16, 1_024)]
    public int Count { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _numbers = Enumerable.Range(0, Count).ToArray();
        _items = _numbers.Select(item => item.ToString()).ToArray();
        string expected = Count == 0 ? Empty : string.Join(", ", _items);
        string quoted = Count == 0 ? Empty : string.Join(", ", _items.Select(item => $"'{item}'"));
        if (Text() != expected || QuotedNumbers() != quoted)
        {
            throw new InvalidOperationException("Unexpected text.");
        }
    }

    [Benchmark]
    public string Text() => _items.ToSingleString(Empty, ", ", static item => item);

    [Benchmark]
    public string QuotedNumbers() => _numbers.ToSingleString(Empty);
}
