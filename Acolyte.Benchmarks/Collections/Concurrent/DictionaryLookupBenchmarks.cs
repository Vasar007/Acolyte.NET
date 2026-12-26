#pragma warning disable CS0618 // The obsolete members work until version 5.0.

using System;
using System.Collections.Concurrent;
using System.Linq;
using Acolyte.Collections.Concurrent;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks.Collections.Concurrent;

[MemoryDiagnoser]
public class DictionaryLookupBenchmarks
{
    private const string NewValue = "new";
    private const int Key = 7;
    private readonly ConcurrentDictionary<int, string> _dictionary = new(
        Enumerable.Range(0, 64).ToDictionary(key => key, key => key.ToString())
    );
    private readonly ConcurrentDictionary<int, string> _empty = new();
    private readonly object _argument = new();

    [GlobalSetup]
    public void Setup()
    {
        if (ExistingKey() != "7" || ExistingKeyWithArgument() != "7" || MissingKey() != NewValue)
        {
            throw new InvalidOperationException("Unexpected dictionary result.");
        }
    }

    [Benchmark]
    public string? ExistingKey()
    {
        return _dictionary.IsAddedNotGotten(Key, static _ => NewValue, out string? value) ? null : value;
    }

    // Call the library method and not the member of the dictionary.
    [Benchmark]
    public string ExistingKeyWithArgument() => ConcurrentDictionaryExtensions.GetOrAdd(
        _dictionary, Key, _argument, static (_, _) => NewValue
    );

    [Benchmark]
    public string? MissingKey()
    {
        bool added = _empty.IsAddedNotGotten(Key, static _ => NewValue, out string? value);
        _empty.TryRemove(Key, out _);
        return added ? value : null;
    }
}
