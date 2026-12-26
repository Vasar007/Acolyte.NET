module Acolyte.Functional.Tests.Cases.Core.TaskOperations

open System.Threading.Tasks
open Acolyte.Functional.Core
open Acolyte.Tests.Cases.Parameterized

type TaskOperation =
    | OptionBind = 0
    | OptionMap = 1
    | ResultBind = 2
    | ResultMap = 3

type internal TaskOperationCases() =
    inherit BaseParameterizedTestCase<TaskOperation>()

    override _.GetValues() =
        [ TaskOperation.OptionBind
          TaskOperation.OptionMap
          TaskOperation.ResultBind
          TaskOperation.ResultMap ]

/// Starts the callback work. Each operation expects a different result type.
type internal ITaskWork =
    abstract Start<'T> : result: 'T -> Task<'T>

let internal start operation (work: ITaskWork) : Task =
    let value = 7

    match operation with
    | TaskOperation.OptionBind -> Option.bindTask (Some >> work.Start) (Some value)
    | TaskOperation.OptionMap -> Option.mapTask work.Start (Some value)
    | TaskOperation.ResultBind -> Result.bindTask (Ok >> work.Start<Result<int, string>>) (Ok value)
    | TaskOperation.ResultMap -> Result.mapTask work.Start (Ok value: Result<int, string>)
    | _ -> invalidArg (nameof operation) "Unknown task operation."
