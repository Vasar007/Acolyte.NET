module Acolyte.Functional.Tests.Cases.Collections.AggregateCases

open Acolyte.Functional.Collections
open Acolyte.Tests.Cases.Parameterized

type Aggregate =
    | Reduce = 0
    | Min = 1
    | MinBy = 2
    | Max = 3
    | MaxBy = 4
    | Average = 5
    | AverageBy = 6

type internal AggregateCases() =
    inherit BaseParameterizedTestCase<Aggregate>()

    override _.GetValues() =
        [ Aggregate.Reduce
          Aggregate.Min
          Aggregate.MinBy
          Aggregate.Max
          Aggregate.MaxBy
          Aggregate.Average
          Aggregate.AverageBy ]

type internal CallbackAggregateCases() =
    inherit BaseParameterizedTestCase<Aggregate>()

    override _.GetValues() =
        [ Aggregate.Reduce; Aggregate.MinBy; Aggregate.MaxBy; Aggregate.AverageBy ]

/// The callback sees the items if the operation has one. Reduce starts with the second item.
let internal aggregateWith (visit: float -> float) aggregate (source: seq<float>) =
    match aggregate with
    | Aggregate.Reduce -> SeqEx.tryReduce (fun sum item -> sum + visit item) source
    | Aggregate.Min -> SeqEx.tryMin source
    | Aggregate.MinBy -> SeqEx.tryMinBy visit source
    | Aggregate.Max -> SeqEx.tryMax source
    | Aggregate.MaxBy -> SeqEx.tryMaxBy visit source
    | Aggregate.Average -> SeqEx.tryAverage source
    | Aggregate.AverageBy -> SeqEx.tryAverageBy visit source
    | _ -> invalidArg (nameof aggregate) "Unknown aggregate."

let internal aggregate kind source = aggregateWith id kind source
