module Acolyte.Functional.Tests.Utils.NullableValueToOptionTests

open System
open Acolyte.Functional
open Acolyte.Functional.Tests.Helpers
open Acolyte.Tests.Cases.Parameterized
open Acolyte.Tests.Creators
open Xunit


// Cannot combine this tests with "nullableReferenceToOption" because input arguments are too different.

/// region: Private Methods

let customEquals (expected: Nullable<'T>) (actual: option<'T>) =
    Assert.Equal<'T option>(Option.ofNullable expected, actual)

/// endregion

/// region: Null Values

[<Fact>]
let public ``"nullableValueToOption" can process null reference`` () =
    // Arrange.
    let expectedResult = Nullable<int32>()

    // Act.
    let actualResult = Utils.nullableValueToOption expectedResult

    // Assert.
    actualResult |> customEquals expectedResult

/// endregion

/// region: Empty Values

[<Fact>]
let public ``"nullableValueToOption" converts non-null empty object to the specified type`` () =
    // Arrange.
    let expectedResult = Nullable<int32>(0)

    // Act.
    let actualResult = Utils.nullableValueToOption expectedResult

    // Assert.
    actualResult |> customEquals expectedResult

/// endregion

/// region: Predefined Values

[<Fact>]
let public ``"nullableValueToOption" converts non-null object with predefined items to the specified type`` () =
    // Arrange.
    let expectedResult = Nullable<int32>(42)

    // Act.
    let actualResult = Utils.nullableValueToOption expectedResult

    // Assert.
    actualResult |> customEquals expectedResult

/// endregion

/// region: Some Values

[<Theory>]
[<ClassData(typeof<PositiveTestCases>)>]
let public ``"nullableValueToOption" converts non-null object with some items to the specified type``
    (count: int32) =
    // Arrange.
    let listWithNullables = FsTestDataCreator.createRandomNullableInt32List count

    // Act.
    let actualResult = listWithNullables |> List.map Utils.nullableValueToOption

    // Assert.
    actualResult
        |> List.map2 customEquals listWithNullables

/// endregion

/// region: Random Values

[<Fact>]
let public ``"nullableValueToOption" converts non-null object with random items to the specified type`` () =
    // Arrange.
    let expectedResult = TestDataCreator.CreateRandomNullableInt32()

    // Act.
    let actualResult = Utils.nullableValueToOption expectedResult

    // Assert.
    actualResult |> customEquals expectedResult

/// endregion

/// region: Extended Logical Coverage

[<Theory>]
[<InlineData(null)>]
[<InlineData(0)>]
[<InlineData(42)>]
let public ``"nullableValueToOption" and "Option.toNullable" give back the original value`` (original: Nullable<int>) =
    // Act.
    let restored = original |> Utils.nullableValueToOption |> Option.toNullable

    // Assert.
    Assert.Equal<Nullable<int>>(original, restored)

/// endregion

