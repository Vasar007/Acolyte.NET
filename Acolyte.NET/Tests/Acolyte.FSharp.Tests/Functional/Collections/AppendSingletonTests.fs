module Acolyte.Functional.Tests.Collections.AppendSingletontonTests

open System
open Acolyte.Functional.Collections
open Acolyte.Functional.Tests.Cases.Collections.AppendSingleton
open Acolyte.Functional.Tests.Helpers
open Acolyte.Tests.Collections
open Acolyte.Tests.Creators
open FsUnit.Xunit
open Swensen.Unquote
open Xunit


/// region: Null Values

[<Theory>]
[<ClassData(typeof<AppendSingletonTestCases< int32 >>)>]
let public ``"appendSingleton" throw an exception if argument "source" is null``
    (parameters: TestCaseParameters< int32 >) =
    // Arrange & Act & Assert.
    raises<ArgumentNullException> <@ parameters.ActualFactory Unchecked.defaultof<int> null @>

/// endregion

/// region: Empty Values

[<Theory>]
[<ClassData(typeof<AppendSingletonTestCases< int32 >>)>]
let public ``"appendSingleton" appends item to the empty collection``
    (parameters: TestCaseParameters< int32 >) =
    // Arrange.
    let emptySeq = Seq.empty |> parameters.Conversion
    let itemToAppend = 1
    let expectedSeq = emptySeq
                      |> parameters.ExpectedFactory itemToAppend
                      |> Seq.toList

    // Act.
    let actualSeq = emptySeq
                    |> parameters.ActualFactory itemToAppend
                    |> Seq.toList

    // Assert.
    actualSeq |> should equal expectedSeq

/// endregion

/// region: Predefined Values

[<Theory>]
[<ClassData(typeof<AppendSingletonTestCases< int32 >>)>]
let public ``"appendSingleton" puts the item after all source items``
    (parameters: TestCaseParameters< int32 >) =
    // Arrange.
    let predefinedSeq = [ 1..3 ]
                        |> seq
                        |> parameters.Conversion
    let itemToAppend = 4
    let expectedSeq = [ 1; 2; 3; 4 ]

    // Act.
    let actualSeq = predefinedSeq
                    |> parameters.ActualFactory itemToAppend
                    |> Seq.toList

    // Assert.
    actualSeq |> should equal expectedSeq

/// endregion

/// region: Some Values

[<Theory>]
[<ClassData(typeof<AppendSingletonWithPositiveTestCases< int32 >>)>]
let public ``"appendSingleton" appends item for collection with some items``
    (parameters: TestCaseParametersWithCount< int32 >) =
    // Arrange.
    let seqWithSomeItems = FsTestDataCreator.createRandomInt32Seq parameters.Count
                           |> parameters.Common.Conversion
    let itemToAppend = TestDataCreator.CreateRandomInt32()
    let expectedSeq = seqWithSomeItems
                      |> parameters.Common.ExpectedFactory itemToAppend
                      |> Seq.toList

    // Act.
    let actualSeq = seqWithSomeItems
                    |> parameters.Common.ActualFactory itemToAppend
                    |> Seq.toList

    // Assert.
    actualSeq |> should equal expectedSeq

/// endregion

/// region: Random Values

[<Theory>]
[<ClassData(typeof<AppendSingletonTestCases< int32 >>)>]
let public ``"appendSingleton" skips or does not skip items for random collection``
    (parameters: TestCaseParameters< int32 >) =
    // Arrange.
    let count = TestDataCreator.GetRandomCountNumber()
    let randomdSeq = FsTestDataCreator.createRandomInt32Seq count
                     |> parameters.Conversion
    let itemToAppend = TestDataCreator.CreateRandomInt32()
    let expectedSeq = randomdSeq
                      |> parameters.ExpectedFactory itemToAppend
                      |> Seq.toList

    // Act.
    let actualSeq = randomdSeq
                    |> parameters.ActualFactory itemToAppend
                    |> Seq.toList

    // Assert.
    actualSeq |> should equal expectedSeq

/// endregion

/// region: Extended Logical Coverage

[<Fact>]
let public ``"SeqEx.appendSingleton" reads the source only as needed`` () =
    // Arrange.
    let source = ExplosiveEnumerable.CreateNotExplosive([ 1..3 ])

    // Act.
    let result = SeqEx.appendSingleton 4 source

    // Assert.
    CustomAssert.True(source.VerifyNoIterationsNoGetEnumeratorCalls())
    result |> Seq.head |> should equal 1
    CustomAssert.True(source.VerifyOnce(1))

[<Theory>]
[<ClassData(typeof<AppendSingletonTestCases< int32 >>)>]
let public ``"appendSingleton" enumerates the source once for the full result``
    (parameters: TestCaseParameters< int32 >) =
    // Arrange.
    let originalCollection = [ 1..4 ]
    let collection = originalCollection
                     |> seq
                     |> parameters.Conversion
    let explosive = ExplosiveEnumerable.CreateNotExplosive(collection)
    let itemToAppend = 5
    let expectedSeq = collection
                      |> parameters.ExpectedFactory itemToAppend
                      |> Seq.toList

    // Act.
    let actualSeq = explosive
                    |> seq
                    |> parameters.ActualFactory itemToAppend
                    |> Seq.toList

    // Assert.
    actualSeq |> should equal expectedSeq
    CustomAssert.True(explosive.VerifyOnceEnumerateWholeCollection(originalCollection))

/// endregion
