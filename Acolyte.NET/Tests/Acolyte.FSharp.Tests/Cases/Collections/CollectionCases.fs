module Acolyte.Functional.Tests.Cases.Collections.CollectionCases

open Acolyte.Tests.Cases.Parameterized

// xUnit v2 can list each row separately when the arguments are an enum and an integer.
type CollectionKind =
    | Sequence = 0
    | List = 1
    | Array = 2

let private collections = [ CollectionKind.Sequence; CollectionKind.List; CollectionKind.Array ]

type internal CollectionCases() =
    inherit BaseParameterizedTestCase<CollectionKind>()

    override _.GetValues() = collections

let private withCounts counts =
    seq {
        for collection in collections do
            for count in counts do
                yield struct (collection, count)
    }

type internal PositiveCountCases() =
    inherit BaseParameterizedTestCase<struct (CollectionKind * int)>(flattenValueTuple = true)

    override _.GetValues() = withCounts (PositiveTestCases().GetValues())

type internal NonPositiveCountCases() =
    inherit BaseParameterizedTestCase<struct (CollectionKind * int)>(flattenValueTuple = true)

    override _.GetValues() = withCounts (NegativeWithZeroTestCases().GetValues())
