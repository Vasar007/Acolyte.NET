module Acolyte.Functional.Tests.Collections.SkipSafeTests

open System
open Acolyte.Functional.Collections
open Acolyte.Functional.Tests.Cases.Collections.CollectionCases
open Acolyte.Functional.Tests.Helpers
open Acolyte.Tests.Collections
open FsUnit.Xunit
open Xunit

let private skipSafe collection count (source: 'T list) =
    match collection with
    | CollectionKind.Sequence -> SeqEx.skipSafe count source |> Seq.toList
    | CollectionKind.List -> ListEx.skipSafe count source
    | CollectionKind.Array -> List.toArray source |> ArrayEx.skipSafe count |> Array.toList
    | _ -> invalidArg (nameof collection) "Unknown collection type."

[<Theory; ClassData(typeof<CollectionCases>)>]
let ``skipSafe rejects a null source even when the count is zero`` collection =
    // Arrange.
    let count = 0
    let invoke () =
        match collection with
        | CollectionKind.Sequence -> SeqEx.skipSafe count null |> ignore
        | CollectionKind.List -> ListEx.skipSafe count Unchecked.defaultof<int list> |> ignore
        | CollectionKind.Array -> ArrayEx.skipSafe count null |> ignore
        | _ -> invalidArg (nameof collection) "Unknown collection type."

    // Act & Assert.
    FsTestHelper.actionShouldThrowWithParamName<ArgumentNullException> "source" invoke |> ignore

[<Theory; ClassData(typeof<CollectionCases>)>]
let ``skipSafe returns an empty result for an empty source`` collection =
    // Arrange, Act & Assert.
    skipSafe collection 1 ([]: int list) |> should be Empty

[<Theory; ClassData(typeof<CollectionCases>)>]
let ``skipSafe keeps the order and duplicates after the skipped prefix`` collection =
    // Arrange.
    let source = [ 1; 3; 2; 3 ]

    // Act & Assert.
    skipSafe collection 1 source |> should equal [ 3; 2; 3 ]

[<Theory; ClassData(typeof<NonPositiveCountCases>)>]
let ``skipSafe keeps every item for a nonpositive count`` collection count =
    // Arrange.
    let source = [ 1..3 ]

    // Act & Assert.
    skipSafe collection count source |> should equal source

[<Theory; ClassData(typeof<PositiveCountCases>)>]
let ``skipSafe returns the items after the requested count`` collection count =
    // Arrange.
    let last = count + 1
    let source = [ 0..last ]

    // Act & Assert.
    skipSafe collection count source |> should equal [ count; last ]

[<Theory; ClassData(typeof<PositiveCountCases>)>]
let ``skipSafe returns an empty result when the count equals the length`` collection count =
    // Arrange.
    let source = [ 1..count ]

    // Act & Assert.
    skipSafe collection count source |> should be Empty

[<Theory; ClassData(typeof<PositiveCountCases>)>]
let ``skipSafe returns an empty result when the count exceeds the length`` collection length =
    // Arrange.
    let source = [ 1..length ]
    let count = length + 1

    // Act & Assert.
    skipSafe collection count source |> should be Empty

[<Theory; ClassData(typeof<CollectionCases>)>]
let ``skipSafe stops at the end of a short source for the largest count`` collection =
    // Arrange.
    let source = [ 1..3 ]

    // Act & Assert.
    skipSafe collection Int32.MaxValue source |> should be Empty

[<Theory; ClassData(typeof<CollectionCases>)>]
let ``skipSafe keeps a null item after the skipped prefix`` collection =
    // Arrange.
    let source = [ "first"; null ]

    // Act & Assert.
    skipSafe collection 1 source |> should equal [ (null: string) ]

[<Fact>]
let ``ListEx.skipSafe shares the rest of the source list`` () =
    // Arrange.
    let rest = [ 3; 4 ]
    let source = 1 :: 2 :: rest

    // Act.
    let actual = ListEx.skipSafe 2 source

    // Assert.
    Assert.Same(rest, actual)

[<Theory>]
[<InlineData(-1)>]
[<InlineData(0)>]
let ``ArrayEx.skipSafe returns a new array when it keeps every item`` count =
    // Arrange.
    let source = [| "only" |]

    // Act & Assert.
    Assert.NotSame(source, ArrayEx.skipSafe count source)

[<Fact>]
let ``ArrayEx.skipSafe leaves the source array intact`` () =
    // Arrange.
    let source = [| 1; 2; 3; 4 |]
    let original = Array.copy source

    // Act.
    let actual = ArrayEx.skipSafe 2 source

    // Assert.
    actual |> should equal [| 3; 4 |]
    source |> should equal original

[<Fact>]
let ``SeqEx.skipSafe reads only the prefix and the first requested item`` () =
    // Arrange.
    let source = ExplosiveEnumerable.CreateNotExplosive([ 1..4 ])
    let count = 2

    // Act.
    let result = SeqEx.skipSafe count source

    // Assert.
    CustomAssert.True(source.VerifyNoIterationsNoGetEnumeratorCalls())
    result |> Seq.head |> should equal 3
    CustomAssert.True(source.VerifyOnce(count + 1))

[<Fact>]
let ``SeqEx.skipSafe reads the source once for the full result`` () =
    // Arrange.
    let items = [ 1..4 ]
    let source = ExplosiveEnumerable.CreateNotExplosive(items)

    // Act.
    let actual = SeqEx.skipSafe 2 source |> Seq.toList

    // Assert.
    actual |> should equal [ 3; 4 ]
    CustomAssert.True(source.VerifyOnceEnumerateWholeCollection(items))

[<Fact>]
let ``SeqEx.skipSafe skips the prefix for each read of the result`` () =
    // Arrange.
    let result = SeqEx.skipSafe 1 [ "header"; "row" ]

    // Act.
    let reads = List.init 2 (fun _ -> Seq.toList result)

    // Assert.
    reads |> should equal [ [ "row" ]; [ "row" ] ]

[<Fact>]
let ``SeqEx.skipSafe stops at the end of a short source and releases it`` () =
    // Arrange.
    let items = [ 1; 2 ]
    let source = new OneShotSequence<int>(items)

    // Act.
    let actual = SeqEx.skipSafe (items.Length + 1) source |> Seq.toList

    // Assert.
    actual |> should be Empty
    source.Reads |> should equal (items.Length + 1)
    source.Fetches |> should equal 0
    source.Disposals |> should equal 1

[<Fact>]
let ``SeqEx.skipSafe releases the source when the caller stops early`` () =
    // Arrange.
    let source = new OneShotSequence<int>([ 1..5 ])

    // Act.
    let actual = SeqEx.skipSafe 2 source |> Seq.head

    // Assert.
    actual |> should equal 3
    source.Reads |> should equal 3
    source.Fetches |> should equal 1
    source.Disposals |> should equal 1
