module Acolyte.Functional.Tests.Cases.Throw.ThrowModule

open Acolyte.Tests.Cases.Parameterized

type Guard =
    | IfNull = 0
    | IfNullValue = 1
    | CheckIfNull = 2
    | CheckIfNullValue = 3

let private guards =
    [ Guard.IfNull; Guard.IfNullValue; Guard.CheckIfNull; Guard.CheckIfNullValue ]

type internal GuardCases() =
    inherit BaseParameterizedTestCase<Guard>()

    override _.GetValues() = guards

type internal GuardCountCases() =
    inherit BaseParameterizedTestCase<struct (Guard * int)>(flattenValueTuple = true)

    override _.GetValues() =
        let largeArraySize = 65_536
        let counts = Seq.append (PositiveTestCases().GetValues()) [ largeArraySize ]
        seq {
            for guard in guards do
                for count in counts do
                    yield struct (guard, count)
        }
