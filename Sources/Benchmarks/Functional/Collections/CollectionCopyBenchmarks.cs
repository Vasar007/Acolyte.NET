using System;
using System.Collections.Generic;
using System.Linq;
using Acolyte.Functional.Collections;
using BenchmarkDotNet.Attributes;
using Microsoft.FSharp.Collections;

namespace Acolyte.Benchmarks.Functional.Collections;

[MemoryDiagnoser]
public class CollectionCopyBenchmarks
{
    private const int Item = -1;
    private int[] _array = [];
    private FSharpList<int> _list = FSharpList<int>.Empty;

    [Params(16, 1024)]
    public int Count { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _array = Enumerable.Range(0, Count).ToArray();
        _list = ListModule.OfSeq(_array);

        int[] half = _array[(Count / 2)..];
        int[] longer = [.._array, Item];
        Check(half, ListSkipHalf());
        Check([], ListSkipPastEnd());
        Check(longer, ListAppend());
        Check(half, ArraySkipHalf());
        Check(_array, ArraySkipNone());
        Check(longer, ArrayAppend());
        if (ReferenceEquals(_array, ArraySkipNone())) throw new InvalidOperationException("Expected a copy.");
    }

    [Benchmark]
    public FSharpList<int> ListSkipHalf() => ListEx.skipSafe(Count / 2, _list);

    [Benchmark]
    public FSharpList<int> ListSkipPastEnd() => ListEx.skipSafe(Count + 1, _list);

    [Benchmark]
    public FSharpList<int> ListAppend() => ListEx.appendSingleton(Item, _list);

    [Benchmark]
    public int[] ArraySkipHalf() => ArrayEx.skipSafe(Count / 2, _array);

    [Benchmark]
    public int[] ArraySkipNone() => ArrayEx.skipSafe(0, _array);

    [Benchmark]
    public int[] ArrayAppend() => ArrayEx.appendSingleton(Item, _array);

    private static void Check(IEnumerable<int> expected, IEnumerable<int> actual)
    {
        if (!expected.SequenceEqual(actual)) throw new InvalidOperationException("Unexpected result.");
    }
}
