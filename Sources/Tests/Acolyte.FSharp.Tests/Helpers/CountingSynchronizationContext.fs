namespace Acolyte.Functional.Tests.Helpers

open System.Threading

/// Counts the continuations that return to the context of the caller.
type internal CountingSynchronizationContext() =
    inherit SynchronizationContext()

    let mutable posts = 0

    member _.Posts = Volatile.Read &posts

    override this.Post(callback, state) =
        Interlocked.Increment &posts |> ignore
        base.Post(callback, state)
