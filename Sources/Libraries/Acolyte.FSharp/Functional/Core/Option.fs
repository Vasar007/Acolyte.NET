module Acolyte.Functional.Core.Option

open System.Threading.Tasks

let public bindAsync fAsync option =
    async {
        match option with
            | Some some -> return! fAsync some
            | None -> return None
    }

let public mapAsync fAsync option =
    async {
        match option with
            | Some some ->
                let! newSome = fAsync some
                return Some newSome
            | None -> return None
    }

/// <summary>
/// Passes the value in Some to a callback that returns a task with the next option.
/// </summary>
/// <param name="fTask">
/// The callback to run once for Some. Capture a cancellation token in it to cancel the work.
/// </param>
/// <param name="option">The input to unwrap. For an empty option, the callback does not run.</param>
/// <returns>
/// A task with the option from the callback, or None.
/// An OperationCanceledException from the callback cancels the task. Any other exception fails it.
/// </returns>
let public bindTask (fTask: 'T -> Task<'U option>) option =
    task {
        match option with
            | Some some -> return! (fTask some).ConfigureAwait(false)
            | None -> return None
    }

/// <summary>
/// Passes the value in Some to a callback that returns a task and wraps its result in Some.
/// </summary>
/// <param name="fTask">
/// The callback to run once for Some. Capture a cancellation token in it to cancel the work.
/// </param>
/// <param name="option">The input to unwrap. For an empty option, the callback does not run.</param>
/// <returns>
/// A task with the mapped value in Some, or None.
/// An OperationCanceledException from the callback cancels the task. Any other exception fails it.
/// </returns>
let public mapTask (fTask: 'T -> Task<'U>) option =
    task {
        match option with
            | Some some ->
                let! newSome = (fTask some).ConfigureAwait(false)
                return Some newSome
            | None -> return None
    }
