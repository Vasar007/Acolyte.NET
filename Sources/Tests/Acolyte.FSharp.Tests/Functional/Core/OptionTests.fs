module Acolyte.Functional.Tests.Core.OptionTests

open Acolyte.Functional.Core
open Xunit

[<Fact>]
let public ``bindAsync passes the value once and returns the callback option`` () =
    // Arrange.
    let input = 7
    let calls = ResizeArray<int>()
    let bind value = async {
        calls.Add value
        return Some (string value)
    }

    // Act.
    let actual = Option.bindAsync bind (Some input) |> Async.RunSynchronously

    // Assert.
    Assert.Equal(input, Assert.Single calls)
    Assert.Equal<string option>(Some "7", actual)

[<Fact>]
let public ``bindAsync returns None when the callback rejects the value`` () =
    // Arrange.
    let rejectNegative value = async { return if value < 0 then None else Some value }

    // Act.
    let actual = Option.bindAsync rejectNegative (Some -1) |> Async.RunSynchronously

    // Assert.
    Assert.Equal<int option>(None, actual)

[<Fact>]
let public ``bindAsync skips the callback for None`` () =
    // Arrange.
    let unexpected _ = failwith "bindAsync called the callback for None."

    // Act.
    let actual = Option.bindAsync unexpected None |> Async.RunSynchronously

    // Assert.
    Assert.Equal<int option>(None, actual)

[<Fact>]
let public ``mapAsync passes the value once and wraps the mapped value in Some`` () =
    // Arrange.
    let input = 6
    let calls = ResizeArray<int>()
    let map value = async {
        calls.Add value
        return value * 2
    }

    // Act.
    let actual = Option.mapAsync map (Some input) |> Async.RunSynchronously

    // Assert.
    Assert.Equal(input, Assert.Single calls)
    Assert.Equal<int option>(Some 12, actual)

[<Fact>]
let public ``mapAsync skips the callback for None`` () =
    // Arrange.
    let unexpected _ = failwith "mapAsync called the callback for None."

    // Act.
    let actual = Option.mapAsync unexpected None |> Async.RunSynchronously

    // Assert.
    Assert.Equal<int option>(None, actual)
