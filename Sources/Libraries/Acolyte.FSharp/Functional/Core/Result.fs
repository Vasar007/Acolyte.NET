module Acolyte.Functional.Core.Result

open System.Threading.Tasks

let public bindAsync fAsync result =
    async {
        match result with
            | Ok ok -> return! fAsync ok
            | Error error -> return Error error
    }

let public mapAsync fAsync result =
    async {
        match result with
            | Ok ok ->
                let! newOk = fAsync ok
                return Ok newOk
            | Error error -> return Error error
    }

/// <summary>
/// Passes the value in Ok to a callback that returns a task with the next result.
/// </summary>
/// <param name="fTask">
/// The callback to run once for Ok. Capture a cancellation token in it to cancel the work.
/// </param>
/// <param name="result">The input to unwrap. For an error, the callback does not run.</param>
/// <returns>
/// A task with the result from the callback, or the original error.
/// An OperationCanceledException from the callback cancels the task. Any other exception fails it.
/// </returns>
let public bindTask (fTask: 'T -> Task<Result<'U, 'TError>>) result =
    task {
        match result with
            | Ok ok -> return! (fTask ok).ConfigureAwait(false)
            | Error error -> return Error error
    }

/// <summary>
/// Passes the value in Ok to a callback that returns a task and wraps its result in Ok.
/// </summary>
/// <param name="fTask">
/// The callback to run once for Ok. Capture a cancellation token in it to cancel the work.
/// </param>
/// <param name="result">The input to unwrap. For an error, the callback does not run.</param>
/// <returns>
/// A task with the mapped value in Ok, or the original error.
/// An OperationCanceledException from the callback cancels the task. Any other exception fails it.
/// </returns>
let public mapTask (fTask: 'T -> Task<'U>) result =
    task {
        match result with
            | Ok ok ->
                let! newOk = (fTask ok).ConfigureAwait(false)
                return Ok newOk
            | Error error -> return Error error
    }
