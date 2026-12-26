using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Acolyte.Collections.Concurrent;
using Acolyte.Tests.Threading;
using Xunit;

namespace Acolyte.Tests.Collections.Concurrent;

public sealed class ConcurrentHashSetTests
{
    private static readonly TimeSpan ReadLimit = TimeSpan.FromSeconds(10);

    private static readonly Dictionary<string, Action<ISet<int>, IEnumerable<int>>> Changes = new()
    {
        [nameof(ISet<int>.ExceptWith)] = (set, other) => set.ExceptWith(other),
        [nameof(ISet<int>.IntersectWith)] = (set, other) => set.IntersectWith(other),
        [nameof(ISet<int>.SymmetricExceptWith)] = (set, other) => set.SymmetricExceptWith(other),
        [nameof(ISet<int>.UnionWith)] = (set, other) => set.UnionWith(other),
    };

    private static readonly Dictionary<string, Func<ISet<int>, IEnumerable<int>, bool>> Comparisons = new()
    {
        [nameof(ISet<int>.IsProperSubsetOf)] = (set, other) => set.IsProperSubsetOf(other),
        [nameof(ISet<int>.IsProperSupersetOf)] = (set, other) => set.IsProperSupersetOf(other),
        [nameof(ISet<int>.IsSubsetOf)] = (set, other) => set.IsSubsetOf(other),
        [nameof(ISet<int>.IsSupersetOf)] = (set, other) => set.IsSupersetOf(other),
        [nameof(ISet<int>.Overlaps)] = (set, other) => set.Overlaps(other),
        [nameof(ISet<int>.SetEquals)] = (set, other) => set.SetEquals(other),
    };

    private static readonly int[][] Operands =
    [
        [], [1], [2], [1, 2], [2, 3], [1, 2, 3], [4, 5],
    ];

    public static TheoryData<string> ChangeNames => new(Changes.Keys);

    public static TheoryData<string> ComparisonNames => new(Comparisons.Keys);

    public ConcurrentHashSetTests()
    {
    }

    [Theory]
    [MemberData(nameof(ChangeNames))]
    public void Change_WhileTheOtherSetIsLocked_LeavesThisSetAvailable(string name)
    {
        AssertAvailableDuring((set, other) => Changes[name](set, other));
    }

    [Theory]
    [MemberData(nameof(ComparisonNames))]
    public void Comparison_WhileTheOtherSetIsLocked_LeavesThisSetAvailable(string name)
    {
        AssertAvailableDuring((set, other) => Comparisons[name](set, other));
    }

    [Fact]
    public void AddRange_WhileTheOtherSetIsLocked_LeavesThisSetAvailable()
    {
        AssertAvailableDuring((set, other) => set.AddRange(other));
    }

    [Theory]
    [MemberData(nameof(ChangeNames))]
    public void Change_ForTwoSets_GivesTheResultOfHashSet(string name)
    {
        foreach (int[] first in Operands)
        {
            foreach (int[] second in Operands)
            {
                var expected = new HashSet<int>(first);
                var actual = new ConcurrentHashSet<int>(first);

                Changes[name](expected, second);
                Changes[name](actual, new ConcurrentHashSet<int>(second));

                Assert.Equal(expected.Order(), actual.Order());
            }
        }
    }

    [Theory]
    [MemberData(nameof(ComparisonNames))]
    public void Comparison_ForTwoSets_GivesTheResultOfHashSet(string name)
    {
        foreach (int[] first in Operands)
        {
            foreach (int[] second in Operands)
            {
                bool expected = Comparisons[name](new HashSet<int>(first), second);

                bool actual = Comparisons[name](
                    new ConcurrentHashSet<int>(first), new ConcurrentHashSet<int>(second)
                );

                Assert.Equal(expected, actual);
            }
        }
    }

    [Fact]
    public async Task SetEquals_TheSetItselfDuringWrites_IsAlwaysTrue()
    {
        // Arrange.
        const int item = 1;
        var set = new ConcurrentHashSet<int>();
        int differences = 0;

        // Act. An unlocked copy of the operand could miss a write.
        await ConcurrentCalls.RunAsync(
            ConcurrentCalls.CallCount,
            index =>
            {
                if (index % 2 == 0)
                {
                    set.Add(item);
                    set.Remove(item);
                }
                else if (!set.SetEquals(set))
                {
                    Interlocked.Increment(ref differences);
                }
            }
        );

        // Assert.
        Assert.Equal(0, differences);
    }

    [Fact]
    public void Change_WithTheSetItself_GivesTheResultOfHashSet()
    {
        foreach (string name in Changes.Keys)
        {
            var expected = new HashSet<int>(new[] { 1, 2 });
            var actual = new ConcurrentHashSet<int>(new[] { 1, 2 });

            Changes[name](expected, expected);
            Changes[name](actual, actual);

            Assert.Equal(expected.Order(), actual.Order());
        }
    }

    [Fact]
    public void SetOperations_NullOperand_ReportTheParameter()
    {
        var set = new ConcurrentHashSet<int>();

        Assert.All(Changes.Values, change => Assert.Throws<ArgumentNullException>("other", () => change(set, null!)));
        Assert.All(
            Comparisons.Values, compare => Assert.Throws<ArgumentNullException>("other", () => compare(set, null!))
        );
    }

    private static void AssertAvailableDuring(Action<ConcurrentHashSet<int>, ConcurrentHashSet<int>> operation)
    {
        // Arrange.
        var set = new ConcurrentHashSet<int>(new[] { 1 });
        var other = new ConcurrentHashSet<int>(new[] { 1 });
        bool isAvailable = false;

        // Act. The predicate runs under the lock of the other set.
        ConcurrentWrite.Run(
            start => other.RemoveWhere(
                _ =>
                {
                    start();
                    var reader = new Thread(() => set.Contains(1)) { IsBackground = true };
                    reader.Start();
                    isAvailable = reader.Join(ReadLimit);
                    return false;
                }
            ),
            () => operation(set, other)
        );

        // Assert.
        Assert.True(isAvailable, "The operation held the lock of its set while it waited for the other set.");
    }

    [Theory]
    [MemberData(nameof(ChangeNames))]
    public void Change_BothSetsBecomeEmptyBeforeIt_AddsNoRemovedItem(string name)
    {
        // Arrange.
        var set = new ConcurrentHashSet<int> { 1 };
        var other = new ConcurrentHashSet<int> { 1 };

        // Act. The change starts during the removal, so it waits for this set.
        RemoveFromBothDuring(set, other, () => Changes[name](set, other));

        // Assert.
        Assert.Empty(set.ToArray());
    }

    [Theory]
    [MemberData(nameof(ComparisonNames))]
    public void Comparison_BothSetsBecomeEmptyBeforeIt_ComparesEmptySets(string name)
    {
        // Arrange.
        var set = new ConcurrentHashSet<int> { 1 };
        var other = new ConcurrentHashSet<int> { 1 };
        bool? result = null;

        // Act.
        RemoveFromBothDuring(set, other, () => result = Comparisons[name](set, other));

        // Assert.
        Assert.Equal(Comparisons[name](new HashSet<int>(), []), result);
    }

    [Fact]
    public void Operation_OfAnEmptySet_DoesNotWaitForAWriteToTheOtherSet()
    {
        // Arrange. The other set asks for its next item only after the operations.
        var empty = new ConcurrentHashSet<int>();
        var loading = new ConcurrentHashSet<int>();
        bool isFinished = false;
        bool? hasExpectedResults = null;
        void RunOperations()
        {
            empty.ExceptWith(loading);
            empty.IntersectWith(loading);
            hasExpectedResults = !empty.Overlaps(loading) && !empty.IsProperSupersetOf(loading) && empty.IsSubsetOf(loading);
        }

        IEnumerable<int> GetItems()
        {
            // A busy thread pool can delay a task for seconds, so the operations need their own thread.
            var worker = new Thread(RunOperations) { IsBackground = true };
            worker.Start();
            isFinished = worker.Join(ReadLimit);
            yield return 1;
        }

        // Act.
        loading.AddRange(GetItems());

        // Assert.
        Assert.True(isFinished, $"The operations did not finish within {ReadLimit}.");
        Assert.True(hasExpectedResults);
    }

    [Fact]
    public void Operation_WithAKnownResult_DoesNotCopyTheOtherSet()
    {
        // Arrange. An empty set or the number of items decides each result.
        const int limit = 1_000;
        var empty = new ConcurrentHashSet<int>();
        var large = new ConcurrentHashSet<int>(Enumerable.Range(0, 10_000));
        var equal = new ConcurrentHashSet<int>(large);
        var larger = new ConcurrentHashSet<int>(Enumerable.Range(0, 10_001));
        Func<bool>[] operations =
        [
            () => !empty.Overlaps(large),
            () => empty.IsSubsetOf(large),
            () => empty.IsProperSubsetOf(large),
            () => !empty.IsProperSupersetOf(large),
            () => !empty.SetEquals(large),
            () => !equal.IsProperSubsetOf(large),
            () => !larger.IsSubsetOf(large),
            () => !larger.SetEquals(large),
            () =>
            {
                empty.ExceptWith(large);
                empty.IntersectWith(large);
                return empty.Count == 0;
            }
        ];

        foreach (var operation in operations)
        {
            // Act. The first call can allocate for its compilation.
            Assert.True(operation());
            long before = GC.GetAllocatedBytesForCurrentThread();
            operation();
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;

            // Assert.
            Assert.InRange(allocated, 0, limit);
        }
    }

    [Fact]
    public void AddRange_Null_IsRejected()
    {
        var set = new ConcurrentHashSet<int>();

        Assert.Throws<ArgumentNullException>("values", () => set.AddRange(null!));
    }

    private static void RemoveFromBothDuring(ConcurrentHashSet<int> set, ConcurrentHashSet<int> other, Action operation)
    {
        ConcurrentWrite.Run(
            start => set.RemoveWhere(_ =>
            {
                start();
                other.Clear();
                return true;
            }),
            operation
        );
    }
}
