using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Acolyte.Tests.Linq.ForEachAsync;

/// <summary>
/// Adds the results of the callbacks to the cases of a safe loop.
/// </summary>
public abstract class SafeLoopWithResultTests<TSource> : SafeLoopTests<TSource, string>
    where TSource : class
{
    protected SafeLoopWithResultTests()
    {
    }

    [Fact]
    public async Task Loop_AllItemsSucceed_KeepsTheOrderOfTheResults()
    {
        var outcomes = await Start(CreateSource(CancellationToken.None), CancellationToken.None);

        Assert.Equal(Loop.ExpectedResults, outcomes.Select(outcome => outcome.Ok!));
    }
}
