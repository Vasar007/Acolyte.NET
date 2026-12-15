module Acolyte.Functional.Tests.Core.ResultTests

open Acolyte.Functional.Core
open Xunit

[<Fact>]
let public ``bindAsync passes the value once and returns the callback result`` () =
    // Arrange.
    let input = 7
    let calls = ResizeArray<int>()
    let bind value = async {
        calls.Add value
        return Ok (string value)
    }

    // Act.
    let actual = Result.bindAsync bind (Ok input) |> Async.RunSynchronously

    // Assert.
    Assert.Equal(input, Assert.Single calls)
    Assert.Equal<Result<string, obj>>(Ok "7", actual)

[<Fact>]
let public ``bindAsync preserves the error from the callback`` () =
    // Arrange.
    let error = obj()
    let rejectNegative value = async { return if value < 0 then Error error else Ok value }

    // Act.
    let actual = Result.bindAsync rejectNegative (Ok -1) |> Async.RunSynchronously

    // Assert.
    Assert.Equal<Result<int, obj>>(Error error, actual)

[<Fact>]
let public ``bindAsync skips the callback and preserves the input error`` () =
    // Arrange.
    let error = obj()
    let unexpected _ = failwith "bindAsync called the callback for Error."

    // Act.
    let actual = Result.bindAsync unexpected (Error error) |> Async.RunSynchronously

    // Assert.
    Assert.Equal<Result<int, obj>>(Error error, actual)

[<Fact>]
let public ``mapAsync passes the value once and wraps the mapped value in Ok`` () =
    // Arrange.
    let input = 6
    let calls = ResizeArray<int>()
    let map value = async {
        calls.Add value
        return value * 2
    }

    // Act.
    let actual = Result.mapAsync map (Ok input) |> Async.RunSynchronously

    // Assert.
    Assert.Equal(input, Assert.Single calls)
    Assert.Equal<Result<int, obj>>(Ok 12, actual)

[<Fact>]
let public ``mapAsync skips the callback and preserves the input error`` () =
    // Arrange.
    let error = obj()
    let unexpected _ = failwith "mapAsync called the callback for Error."

    // Act.
    let actual = Result.mapAsync unexpected (Error error) |> Async.RunSynchronously

    // Assert.
    Assert.Equal<Result<int, obj>>(Error error, actual)
