using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Acolyte.Tests.Linq.ForEachAsync;

/// <summary>
/// Adds the results of the callbacks to the cases of a throwing loop.
/// </summary>
public abstract class ThrowingLoopWithResultTests<TSource> : ThrowingLoopTests<TSource>
    where TSource : class
{
    protected ThrowingLoopWithResultTests()
    {
    }

    protected abstract override Task<string[]> Start(TSource source, CancellationToken token);

    [Theory]
    [InlineData(0)]
    [InlineData(ParallelLoopRecorder.ItemCount)]
    public async Task Loop_AllItemsSucceed_KeepsTheOrderOfTheResults(int count)
    {
        Loop = new ParallelLoopRecorder { Count = count };

        string[] results = await Start(CreateSource(CancellationToken.None), CancellationToken.None);

        Assert.Equal(Loop.ExpectedResults, results);
    }
}
