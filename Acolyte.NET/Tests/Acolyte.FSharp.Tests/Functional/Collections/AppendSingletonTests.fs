module Acolyte.Functional.Tests.Collections.AppendSingletonTests

open System
open Acolyte.Functional.Collections
open Acolyte.Functional.Tests.Cases.Collections.CollectionCases
open Acolyte.Functional.Tests.Helpers
open Acolyte.Tests.Collections
open FsUnit.Xunit
open Xunit

let private appendSingleton collection item (source: 'T list) =
    match collection with
    | CollectionKind.Sequence -> SeqEx.appendSingleton item source |> Seq.toList
    | CollectionKind.List -> ListEx.appendSingleton item source
    | CollectionKind.Array -> List.toArray source |> ArrayEx.appendSingleton item |> Array.toList
    | _ -> invalidArg (nameof collection) "Unknown collection type."

[<Theory; ClassData(typeof<CollectionCases>)>]
let ``appendSingleton rejects a null source immediately`` collection =
    // Arrange.
    let item = 1
    let invoke () =
        match collection with
        | CollectionKind.Sequence -> SeqEx.appendSingleton item null |> ignore
        | CollectionKind.List -> ListEx.appendSingleton item Unchecked.defaultof<int list> |> ignore
        | CollectionKind.Array -> ArrayEx.appendSingleton item null |> ignore
        | _ -> invalidArg (nameof collection) "Unknown collection type."

    // Act & Assert.
    FsTestHelper.actionShouldThrowWithParamName<ArgumentNullException> "source" invoke |> ignore

[<Theory; ClassData(typeof<CollectionCases>)>]
let ``appendSingleton returns only the new item for an empty source`` collection =
    // Arrange.
    let item = 1

    // Act & Assert.
    appendSingleton collection item [] |> should equal [ item ]

[<Theory; ClassData(typeof<CollectionCases>)>]
let ``appendSingleton keeps the original order and adds a duplicate at the end`` collection =
    // Arrange.
    let item = 2
    let source = [ 3; item; 1 ]

    // Act & Assert.
    appendSingleton collection item source |> should equal [ 3; item; 1; item ]

[<Theory; ClassData(typeof<CollectionCases>)>]
let ``appendSingleton accepts a null item`` collection =
    // Arrange.
    let first = "first"

    // Act & Assert.
    appendSingleton collection null [ first ] |> should equal [ first; null ]

[<Theory; ClassData(typeof<PositiveCountCases>)>]
let ``appendSingleton keeps every source item before the new item`` collection length =
    // Arrange.
    let source = [ 1..length ]
    let item = length + 1

    // Act.
    let actual = appendSingleton collection item source

    // Assert.
    actual |> should equal [ 1..item ]

[<Fact>]
let ``ArrayEx.appendSingleton leaves the source array intact`` () =
    // Arrange.
    let source = [| 1; 2; 3 |]
    let original = Array.copy source
    let item = 4

    // Act.
    let actual = ArrayEx.appendSingleton item source

    // Assert.
    actual |> should equal [| 1; 2; 3; item |]
    source |> should equal original

[<Fact>]
let ``SeqEx.appendSingleton reads only the first item when the caller asks for the head`` () =
    // Arrange.
    let first = 1
    let source = ExplosiveEnumerable.CreateNotExplosive([ first; 2; 3 ])

    // Act.
    let result = SeqEx.appendSingleton 4 source

    // Assert.
    CustomAssert.True(source.VerifyNoIterationsNoGetEnumeratorCalls())
    result |> Seq.head |> should equal first
    CustomAssert.True(source.VerifyOnce(1))

[<Fact>]
let ``SeqEx.appendSingleton reads the source once for the full result`` () =
    // Arrange.
    let items = [ 1..4 ]
    let source = ExplosiveEnumerable.CreateNotExplosive(items)
    let item = 5

    // Act.
    let actual = SeqEx.appendSingleton item source |> Seq.toList

    // Assert.
    actual |> should equal [ 1; 2; 3; 4; item ]
    CustomAssert.True(source.VerifyOnceEnumerateWholeCollection(items))
