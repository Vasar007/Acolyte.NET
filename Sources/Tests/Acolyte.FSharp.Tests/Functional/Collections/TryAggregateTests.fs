module Acolyte.Functional.Tests.Collections.TryAggregateTests

open System
open Acolyte.Functional.Collections
open Acolyte.Functional.Tests.Cases.Collections.AggregateCases
open Acolyte.Functional.Tests.Helpers
open FsUnit.Xunit
open Xunit

[<Theory; ClassData(typeof<AggregateCases>)>]
let ``an aggregate rejects a null source`` kind =
    // Arrange.
    let invoke () = aggregate kind null |> ignore

    // Act & Assert.
    FsTestHelper.actionShouldThrowWithParamName<ArgumentNullException> "source" invoke |> ignore

[<Theory; ClassData(typeof<AggregateCases>)>]
let ``an aggregate returns None after one read of an empty source`` kind =
    // Arrange.
    let source = new OneShotSequence<float>([])
    let unexpected _ = failwith "The aggregate called the callback for an empty source."

    // Act.
    let actual = aggregateWith unexpected kind source

    // Assert.
    Assert.Equal<float option>(None, actual)
    source.Reads |> should equal 1
    source.Disposals |> should equal 1

[<Theory; ClassData(typeof<AggregateCases>)>]
let ``an aggregate returns the only item`` kind =
    // Arrange.
    let item = 7.0
    let source = new OneShotSequence<float>([ item ])

    // Act & Assert.
    Assert.Equal<float option>(Some item, aggregate kind source)

[<Theory>]
[<InlineData(Aggregate.Reduce, 14.0)>]
[<InlineData(Aggregate.Min, 2.0)>]
[<InlineData(Aggregate.MinBy, 2.0)>]
[<InlineData(Aggregate.Max, 5.0)>]
[<InlineData(Aggregate.MaxBy, 5.0)>]
[<InlineData(Aggregate.Average, 3.5)>]
[<InlineData(Aggregate.AverageBy, 3.5)>]
let ``an aggregate reads a source once and releases it`` kind expected =
    // Arrange.
    let items = [ 4.0; 2.0; 5.0; 3.0 ]
    let source = new OneShotSequence<float>(items)

    // Act.
    let actual = aggregate kind source

    // Assert.
    Assert.Equal<float option>(Some expected, actual)
    source.Reads |> should equal (items.Length + 1)
    source.Fetches |> should equal items.Length
    source.Disposals |> should equal 1

[<Theory; ClassData(typeof<CallbackAggregateCases>)>]
let ``an exception from the callback stops the read and releases the source`` kind =
    // Arrange.
    let rejected = 2.0
    let source = new OneShotSequence<float>([ 1.0; rejected; 3.0 ])
    let error = InvalidOperationException "The callback rejected the item."
    let visit item = if item = rejected then raise error else item

    // Act & Assert.
    let actual =
        Assert.Throws<InvalidOperationException>(fun () -> aggregateWith visit kind source |> ignore)
    Assert.Same(error, actual)
    source.Reads |> should equal 2
    source.Disposals |> should equal 1

[<Theory>]
[<InlineData(Aggregate.Min)>]
[<InlineData(Aggregate.Max)>]
let ``a failed comparison stops the read and releases the source`` kind =
    // Arrange.
    let find = if kind = Aggregate.Min then SeqEx.tryMin else SeqEx.tryMax
    let source = new OneShotSequence<IComparable>([ 1; "a"; 3 ])

    // Act & Assert.
    Assert.Throws<ArgumentException>(fun () -> find source |> ignore) |> ignore
    source.Reads |> should equal 2
    source.Disposals |> should equal 1

[<Fact>]
let ``tryAverage stops at an overflow and releases the source`` () =
    // Arrange.
    let source = new OneShotSequence<decimal>([ Decimal.MaxValue; 1m; 2m ])

    // Act & Assert.
    Assert.Throws<OverflowException>(fun () -> SeqEx.tryAverage source |> ignore) |> ignore
    source.Reads |> should equal 2
    source.Disposals |> should equal 1

[<Fact>]
let ``tryReduce combines the items from first to last`` () =
    // Arrange.
    let source = [ "a"; "b"; "c" ]
    let calls = ResizeArray<string>()
    let reduction state item =
        calls.Add item
        $"({state}{item})"

    // Act.
    let actual = SeqEx.tryReduce reduction source

    // Assert.
    Assert.Equal<string option>(Some "((ab)c)", actual)
    Assert.Equal<string>([ "b"; "c" ], calls)

// The key of the first item repeats, so a later item with the same key must not win.
[<Fact>]
let ``tryMinBy and tryMaxBy return the first item with the best key`` () =
    // Arrange.
    let source = [ "bb"; "aa"; "ccc"; "ddd"; "eeee"; "ffff"; "g"; "h" ]

    // Act & Assert.
    Assert.Equal<string option>(Some "g", SeqEx.tryMinBy String.length source)
    Assert.Equal<string option>(Some "eeee", SeqEx.tryMaxBy String.length source)

[<Fact>]
let ``a projection sees each item once`` () =
    // Arrange.
    let items = [ 3m; 1m; 2m ]
    let minimum = ResizeArray<decimal>()
    let maximum = ResizeArray<decimal>()
    let average = ResizeArray<decimal>()
    let record (calls: ResizeArray<decimal>) item =
        calls.Add item
        item

    // Act.
    SeqEx.tryMinBy (record minimum) items |> ignore
    SeqEx.tryMaxBy (record maximum) items |> ignore
    SeqEx.tryAverageBy (record average) items |> ignore

    // Assert.
    Assert.Equal<decimal>(items, minimum)
    Assert.Equal<decimal>(items, maximum)
    Assert.Equal<decimal>(items, average)

// Seq.min and Seq.max keep the current item unless a comparison succeeds. NaN never succeeds.
[<Theory>]
[<InlineData(1.0, Double.NaN, 1.0)>]
[<InlineData(Double.NaN, 1.0, Double.NaN)>]
let ``tryMin and tryMax keep the first item next to NaN`` (first: float) (second: float) (expected: float) =
    // Arrange.
    let source = [ first; second ]
    let expected = Some expected

    // Act & Assert.
    Assert.Equal<float option>(expected, SeqEx.tryMin source)
    Assert.Equal<float option>(expected, SeqEx.tryMax source)
    Assert.Equal<float option>(expected, SeqEx.tryMinBy id source)
    Assert.Equal<float option>(expected, SeqEx.tryMaxBy id source)

// The two zeros compare equal. Only the sign bit shows which item won.
[<Theory>]
[<InlineData(0.0, -0.0)>]
[<InlineData(-0.0, 0.0)>]
let ``tryMin and tryMax return the first of two equal items`` (first: float) (second: float) =
    // Arrange.
    let source = [ first; second ]
    let isNegative item = item |> Option.map Double.IsNegative
    let expected = Some (Double.IsNegative first)

    // Act & Assert.
    Assert.Equal<bool option>(expected, isNegative (SeqEx.tryMin source))
    Assert.Equal<bool option>(expected, isNegative (SeqEx.tryMax source))

[<Fact>]
let ``tryMin and tryMax keep a null item in Some`` () =
    // Arrange.
    let source: string list = [ null; null ]

    // Act & Assert.
    Assert.Equal<string option>(Some null, SeqEx.tryMin source)
    Assert.Equal<string option>(Some null, SeqEx.tryMax source)

[<Fact>]
let ``tryAverageBy averages the projected values`` () =
    // Arrange.
    let source = [ "a"; "bb"; "cccccc" ]

    // Act.
    let actual = SeqEx.tryAverageBy (String.length >> decimal) source

    // Assert.
    Assert.Equal<decimal option>(Some 3m, actual)
