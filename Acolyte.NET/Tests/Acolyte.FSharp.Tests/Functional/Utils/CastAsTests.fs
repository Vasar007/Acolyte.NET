module Acolyte.Functional.Tests.Utils.CastAsTests

open Acolyte.Functional
open Acolyte.Functional.Tests.Cases.Utils.CastAs
open Acolyte.Functional.Tests.Helpers
open Acolyte.Tests.Collections
open Xunit

[<Fact>]
let ``castAs returns null for a null array of the target type`` () =
    // Arrange.
    let source: int array = null

    // Act.
    let actual = Utils.castAs<int array> source

    // Assert.
    Assert.Null(actual)

[<Fact>]
let ``castAsOption returns None for a null array of the target type`` () =
    // Arrange.
    let source: int array = null

    // Act.
    let actual = Utils.castAsOption<int array> source

    // Assert.
    Assert.True(actual.IsNone)

[<Fact>]
let ``castAs returns null for a null array of another type`` () =
    // Arrange.
    let source: int array = null

    // Act.
    let actual = Utils.castAs<string array> source

    // Assert.
    Assert.Null(actual)

[<Fact>]
let ``castAsOption returns None for a null array of another type`` () =
    // Arrange.
    let source: int array = null

    // Act.
    let actual = Utils.castAsOption<string array> source

    // Assert.
    Assert.True(actual.IsNone)

[<Theory; ClassData(typeof<ArrayCases>)>]
let ``castAs keeps the original integer array`` input count =
    // Arrange.
    let source = FsTestDataCreator.createCastArray input count

    // Act.
    let actual = Utils.castAs<int array> source

    // Assert.
    Assert.NotNull(actual)
    Assert.Same(source, actual)

[<Theory; ClassData(typeof<ArrayCases>)>]
let ``castAsOption wraps the original integer array in Some`` input count =
    // Arrange.
    let source = FsTestDataCreator.createCastArray input count

    // Act.
    let actual = Utils.castAsOption<int array> source

    // Assert.
    Assert.True(actual.IsSome)
    Assert.NotNull(actual.Value)
    Assert.Same(source, actual.Value)

[<Theory; ClassData(typeof<ArrayCases>)>]
let ``castAs rejects an integer array for a string array target`` input count =
    // Arrange.
    let source = FsTestDataCreator.createCastArray input count

    // Act.
    let actual = Utils.castAs<string array> source

    // Assert.
    Assert.Null(actual)

[<Theory; ClassData(typeof<ArrayCases>)>]
let ``castAsOption rejects an integer array for a string array target`` input count =
    // Arrange.
    let source = FsTestDataCreator.createCastArray input count

    // Act.
    let actual = Utils.castAsOption<string array> source

    // Assert.
    Assert.True(actual.IsNone)

[<Fact>]
let ``castAs rejects an incompatible sequence without requesting an enumerator`` () =
    // Arrange.
    let source = ExplosiveEnumerable.CreateNotExplosive([| 1..4 |])

    // Act.
    let actual = Utils.castAs<string array> source

    // Assert.
    CustomAssert.True(source.VerifyNoIterationsNoGetEnumeratorCalls())
    Assert.Null(actual)

[<Fact>]
let ``castAsOption rejects an incompatible sequence without requesting an enumerator`` () =
    // Arrange.
    let source = ExplosiveEnumerable.CreateNotExplosive([| 1..4 |])

    // Act.
    let actual = Utils.castAsOption<string array> source

    // Assert.
    CustomAssert.True(source.VerifyNoIterationsNoGetEnumeratorCalls())
    Assert.True(actual.IsNone)

[<Fact>]
let ``castAs accepts a sequence interface without requesting an enumerator`` () =
    // Arrange.
    let source = ExplosiveEnumerable.CreateNotExplosive([| 1..4 |])

    // Act.
    let actual = Utils.castAs<seq<int>> source

    // Assert.
    CustomAssert.True(source.VerifyNoIterationsNoGetEnumeratorCalls())
    Assert.Same(source, actual)

[<Fact>]
let ``castAsOption accepts a sequence interface without requesting an enumerator`` () =
    // Arrange.
    let source = ExplosiveEnumerable.CreateNotExplosive([| 1..4 |])

    // Act.
    let actual = Utils.castAsOption<seq<int>> source

    // Assert.
    CustomAssert.True(source.VerifyNoIterationsNoGetEnumeratorCalls())
    Assert.True(actual.IsSome)
    Assert.Same(source, actual.Value)
