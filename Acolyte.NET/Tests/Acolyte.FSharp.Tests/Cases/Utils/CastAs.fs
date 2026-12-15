module Acolyte.Functional.Tests.Cases.Utils.CastAs

open System
open Acolyte.Tests.Cases.Parameterized
open Acolyte.Tests.Creators

type ArrayInput =
    | Empty = 0
    | Predefined = 1
    | PositiveSize = 2
    | SeededSize = 3

type internal ArrayCases() =
    inherit BaseParameterizedTestCase<struct (ArrayInput * int)>(flattenValueTuple = true)

    override _.GetValues() =
        seq {
            yield struct (ArrayInput.Empty, 0)
            yield struct (ArrayInput.Predefined, 3)
            for count in PositiveTestCases().GetValues() do
                yield struct (ArrayInput.PositiveSize, count)
            yield struct (ArrayInput.SeededSize, TestDataCreator.GetRandomCountNumber(Random(127)))
        }
