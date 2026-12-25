using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Acolyte.Common;
using Acolyte.Threading.Tasks;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks.Threading.Tasks;

[MemoryDiagnoser]
public class FailedTaskBenchmarks
{
    private const int FailureInterval = 4;
    private const int Count = 16;
    private readonly Task<int> _succeeded = Task.FromResult(1);
    private readonly Task<int> _canceled = Task.FromCanceled<int>(new CancellationToken(canceled: true));
    private Task<int> _failed = null!;
    private Task<int>[] _mixed = null!;

    [GlobalSetup]
    public async Task Setup()
    {
        // A real operation throws at least once before its task fails.
        _failed = FailAsync();
        await Task.WhenAny(_failed);
        _mixed = Enumerable.Range(0, Count).Select(index => index % FailureInterval == 0 ? _failed : _succeeded).ToArray();

        var failed = await Failed();
        var canceled = await Canceled();
        var mixed = await Mixed();
        if (failed.IsSuccess || failed.Error != _failed.Exception!.InnerException || (await Succeeded()).Ok != 1 ||
            canceled.Error is not TaskCanceledException || mixed.Count(result => !result.IsSuccess) != Count / FailureInterval)
        {
            throw new InvalidOperationException("Unexpected task result.");
        }
    }

    [Benchmark]
    public Task<Result<int, Exception>> Failed() => _failed.WrapResultOrExceptionAsync();

    [Benchmark]
    public Task<Result<NoneResult, Exception>> FailedWithoutResult() => ((Task)_failed).WrapResultOrExceptionAsync();

    [Benchmark]
    public Task<Result<int, Exception>> Succeeded() => _succeeded.WrapResultOrExceptionAsync();

    [Benchmark]
    public Task<Result<int, Exception>> Canceled() => _canceled.WrapResultOrExceptionAsync();

    [Benchmark(OperationsPerInvoke = Count)]
    public Task<Result<int, Exception>[]> Mixed() => TaskHelper.WhenAllResultsOrExceptions(_mixed);

    private static async Task<int> FailAsync()
    {
        await Task.Yield();
        throw new FormatException();
    }
}
