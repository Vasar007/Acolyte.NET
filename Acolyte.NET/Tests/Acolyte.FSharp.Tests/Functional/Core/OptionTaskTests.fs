module Acolyte.Functional.Tests.Core.OptionTaskTests

open System.Threading.Tasks
open Acolyte.Functional.Core
open Xunit

[<Theory>]
[<InlineData(true)>]
[<InlineData(false)>]
let ``bindTask passes the value once and returns the callback option`` completed : Task =
    task {
        // Arrange.
        let input = 7
        let calls = ResizeArray<int>()
        let gate = TaskCompletionSource()
        if completed then gate.SetResult()
        let bind value = task {
            calls.Add value
            do! gate.Task
            return Some (string value)
        }

        // Act.
        let pending = Option.bindTask bind (Some input)
        gate.TrySetResult() |> ignore
        let! actual = pending

        // Assert.
        Assert.Equal(input, Assert.Single calls)
        Assert.Equal<string option>(Some "7", actual)
    }

[<Fact>]
let ``bindTask returns None when the callback rejects the value`` () : Task =
    task {
        // Arrange.
        let rejectNegative value = Task.FromResult(if value < 0 then None else Some value)

        // Act.
        let! actual = Option.bindTask rejectNegative (Some -1)

        // Assert.
        Assert.Equal<int option>(None, actual)
    }

[<Fact>]
let ``bindTask skips the callback for None`` () : Task =
    task {
        // Arrange.
        let unexpected (_: int) : Task<int option> = failwith "bindTask called the callback for None."

        // Act.
        let! actual = Option.bindTask unexpected None

        // Assert.
        Assert.Equal<int option>(None, actual)
    }

[<Theory>]
[<InlineData(true)>]
[<InlineData(false)>]
let ``mapTask passes the value once and wraps the mapped value in Some`` completed : Task =
    task {
        // Arrange.
        let input = 6
        let calls = ResizeArray<int>()
        let gate = TaskCompletionSource()
        if completed then gate.SetResult()
        let map value = task {
            calls.Add value
            do! gate.Task
            return value * 2
        }

        // Act.
        let pending = Option.mapTask map (Some input)
        gate.TrySetResult() |> ignore
        let! actual = pending

        // Assert.
        Assert.Equal(input, Assert.Single calls)
        Assert.Equal<int option>(Some 12, actual)
    }

[<Fact>]
let ``mapTask keeps a null result in Some`` () : Task =
    task {
        // Arrange.
        let missing (_: int) = Task.FromResult<string> null

        // Act.
        let! actual = Option.mapTask missing (Some 1)

        // Assert.
        Assert.Equal<string option>(Some null, actual)
    }

[<Fact>]
let ``mapTask passes a null value from Some to the callback`` () : Task =
    task {
        // Arrange.
        let isMissing (value: string) = Task.FromResult(isNull value)

        // Act.
        let! actual = Option.mapTask isMissing (Some null)

        // Assert.
        Assert.Equal<bool option>(Some true, actual)
    }

[<Fact>]
let ``mapTask skips the callback for None`` () : Task =
    task {
        // Arrange.
        let unexpected (_: int) : Task<int> = failwith "mapTask called the callback for None."

        // Act.
        let! actual = Option.mapTask unexpected None

        // Assert.
        Assert.Equal<int option>(None, actual)
    }
