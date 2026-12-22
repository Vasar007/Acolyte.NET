module Acolyte.Functional.Tests.Core.TaskOutcomeTests

open System
open System.Threading
open System.Threading.Tasks
open Acolyte.Functional.Tests.Cases.Core.TaskOperations
open Acolyte.Functional.Tests.Helpers
open FsUnit.Xunit
open Xunit

let private shouldBeCanceledWith (token: CancellationToken) (actual: Task) =
    task {
        let! error = Assert.ThrowsAnyAsync<OperationCanceledException>(fun () -> actual)
        actual.IsCanceled |> should be True
        error.CancellationToken |> should equal token
    }

[<Theory; ClassData(typeof<TaskOperationCases>)>]
let ``an exception before the callback returns a task fails the returned task`` operation : Task =
    task {
        // Arrange.
        let expected = InvalidOperationException "The callback failed."
        let work = { new ITaskWork with member _.Start _ = raise expected }

        // Act.
        let actual = start operation work

        // Assert.
        let! error = Assert.ThrowsAsync<InvalidOperationException>(fun () -> actual)
        Assert.Same(expected, error)
    }

[<Theory; ClassData(typeof<TaskOperationCases>)>]
let ``a failed callback task fails the returned task`` operation : Task =
    task {
        // Arrange.
        let expected = InvalidOperationException "The work failed."
        let work =
            { new ITaskWork with
                member _.Start _ = task {
                    do! Task.Yield()
                    return raise expected
                } }

        // Act.
        let actual = start operation work

        // Assert.
        let! error = Assert.ThrowsAsync<InvalidOperationException>(fun () -> actual)
        Assert.Same(expected, error)
    }

[<Theory; ClassData(typeof<TaskOperationCases>)>]
let ``a token canceled before the work cancels the returned task`` operation : Task =
    task {
        // Arrange.
        let token = CancellationToken(canceled = true)
        let mutable calls = 0
        let mutable started = false
        let work =
            { new ITaskWork with
                member _.Start result =
                    calls <- calls + 1
                    token.ThrowIfCancellationRequested()
                    started <- true
                    Task.FromResult result }

        // Act.
        let actual = start operation work

        // Assert.
        do! actual |> shouldBeCanceledWith token
        calls |> should equal 1
        started |> should be False
    }

[<Theory; ClassData(typeof<TaskOperationCases>)>]
let ``cancellation during the work cancels the returned task`` operation : Task =
    task {
        // Arrange.
        use source = new CancellationTokenSource()
        let token = source.Token
        let work =
            { new ITaskWork with
                member _.Start result = task {
                    do! Task.Delay(Timeout.InfiniteTimeSpan, token)
                    return result
                } }
        let actual = start operation work
        actual.IsCompleted |> should be False

        // Act.
        source.Cancel()

        // Assert.
        do! actual |> shouldBeCanceledWith token
    }

[<Theory; ClassData(typeof<TaskOperationCases>)>]
let ``the returned task completes without the context of the caller`` operation : Task =
    task {
        // Arrange.
        let context = CountingSynchronizationContext()
        let gate = TaskCompletionSource()
        let mutable callbackContext: SynchronizationContext = null
        let work =
            { new ITaskWork with
                member _.Start result =
                    callbackContext <- SynchronizationContext.Current
                    gate.Task.ContinueWith(
                        Func<Task, _>(fun _ -> result),
                        CancellationToken.None,
                        TaskContinuationOptions.None,
                        TaskScheduler.Default) }

        // Act.
        let previous = SynchronizationContext.Current
        SynchronizationContext.SetSynchronizationContext context
        let actual =
            try start operation work
            finally SynchronizationContext.SetSynchronizationContext previous
        gate.SetResult()
        do! actual

        // Assert.
        Assert.Same(context, callbackContext)
        context.Posts |> should equal 0
    }
