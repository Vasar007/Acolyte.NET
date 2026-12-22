module Acolyte.Functional.Tests.Core.ResultTaskTests

open System.Threading.Tasks
open Acolyte.Functional.Core
open Xunit

[<Fact>]
let ``bindTask passes the value once and returns the callback result`` () : Task =
    task {
        // Arrange.
        let input = 7
        let calls = ResizeArray<int>()
        let gate = TaskCompletionSource()
        let bind value = task {
            calls.Add value
            do! gate.Task
            return Ok (string value)
        }

        // Act.
        let pending = Result.bindTask bind (Ok input)
        gate.SetResult()
        let! actual = pending

        // Assert.
        Assert.Equal(input, Assert.Single calls)
        Assert.Equal<Result<string, obj>>(Ok "7", actual)
    }

[<Fact>]
let ``bindTask preserves the error from the callback`` () : Task =
    task {
        // Arrange.
        let error = obj()
        let rejectNegative value = Task.FromResult(if value < 0 then Error error else Ok value)

        // Act.
        let! actual = Result.bindTask rejectNegative (Ok -1)

        // Assert.
        Assert.Equal<Result<int, obj>>(Error error, actual)
    }

[<Fact>]
let ``bindTask skips the callback and preserves the input error`` () : Task =
    task {
        // Arrange.
        let error = obj()
        let unexpected (_: string) : Task<Result<int, obj>> = failwith "bindTask called the callback for Error."

        // Act.
        let! actual = Result.bindTask unexpected (Error error)

        // Assert.
        Assert.Equal<Result<int, obj>>(Error error, actual)
    }

[<Fact>]
let ``mapTask passes the value once and wraps the mapped value in Ok`` () : Task =
    task {
        // Arrange.
        let input = 6
        let calls = ResizeArray<int>()
        let gate = TaskCompletionSource()
        let map value = task {
            calls.Add value
            do! gate.Task
            return value * 2
        }

        // Act.
        let pending = Result.mapTask map (Ok input)
        gate.SetResult()
        let! actual = pending

        // Assert.
        Assert.Equal(input, Assert.Single calls)
        Assert.Equal<Result<int, obj>>(Ok 12, actual)
    }

[<Fact>]
let ``mapTask skips the callback and preserves the input error`` () : Task =
    task {
        // Arrange.
        let error = obj()
        let unexpected (_: string) : Task<int> = failwith "mapTask called the callback for Error."

        // Act.
        let! actual = Result.mapTask unexpected (Error error)

        // Assert.
        Assert.Equal<Result<int, obj>>(Error error, actual)
    }
