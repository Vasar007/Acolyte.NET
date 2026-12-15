module Acolyte.Functional.Tests.Throw.ThrowModuleTests

open System
open Acolyte.Functional
open Acolyte.Functional.Tests.Cases.Throw.ThrowModule
open Acolyte.Functional.Tests.Helpers
open Acolyte.Tests.Collections
open Xunit

let private check guard value parameterName =
    match guard with
    | Guard.IfNull -> Assert.Same(value, Throw.ifNull value parameterName)
    | Guard.IfNullValue -> Assert.Same(value, Throw.ifNullValue value parameterName)
    | Guard.CheckIfNull -> Throw.checkIfNull value parameterName
    | Guard.CheckIfNullValue -> Throw.checkIfNullValue value parameterName
    | _ -> invalidArg (nameof guard) "Unknown guard."

[<Theory>]
[<ClassData(typeof<GuardCases>)>]
let ``a null value reports the supplied parameter name`` guard =
    // Arrange.
    let parameterName = "items"
    let items: int array = null

    // Act & Assert.
    (fun () -> check guard items parameterName)
    |> FsTestHelper.actionShouldThrowWithParamName<ArgumentNullException> parameterName
    |> ignore

[<Theory>]
[<ClassData(typeof<GuardCases>)>]
let ``a null parameter name fails for a valid value`` guard =
    // Arrange.
    let items = [| 1..3 |]

    // Act & Assert.
    (fun () -> check guard items null)
    |> FsTestHelper.actionShouldThrowWithParamName<ArgumentNullException> "paramName"
    |> ignore

[<Theory>]
[<ClassData(typeof<GuardCases>)>]
let ``a null parameter name fails before a null value`` guard =
    // Arrange.
    let items: int array = null

    // Act & Assert.
    (fun () -> check guard items null)
    |> FsTestHelper.actionShouldThrowWithParamName<ArgumentNullException> "paramName"
    |> ignore

[<Theory>]
[<ClassData(typeof<GuardCases>)>]
let ``an empty array is a valid reference`` guard =
    // Arrange.
    let items: int array = Array.empty

    // Act & Assert.
    check guard items (nameof items)

[<Theory>]
[<ClassData(typeof<GuardCases>)>]
let ``an empty parameter name is valid for a non-null array`` guard =
    // Arrange.
    let items = [| 1..3 |]

    // Act & Assert.
    check guard items String.Empty

[<Theory>]
[<ClassData(typeof<GuardCases>)>]
let ``null elements do not make an array null`` guard =
    // Arrange.
    let items = [| "first"; null; "last" |]

    // Act & Assert.
    check guard items (nameof items)

[<Theory>]
[<ClassData(typeof<GuardCases>)>]
let ``an array can contain both present and absent values`` guard =
    // Arrange.
    let items = [| Some 1; None; Some 3 |]

    // Act & Assert.
    check guard items (nameof items)

[<Theory>]
[<ClassData(typeof<GuardCountCases>)>]
let ``the guard accepts arrays of integers`` guard count =
    // Arrange.
    let items = Array.init count id

    // Act & Assert.
    check guard items (nameof items)

[<Theory>]
[<ClassData(typeof<GuardCountCases>)>]
let ``the guard accepts arrays of optional values`` guard count =
    // Arrange.
    let items = Array.init count (fun index -> if index % 2 = 0 then None else Some index)

    // Act & Assert.
    check guard items (nameof items)

[<Theory>]
[<ClassData(typeof<GuardCases>)>]
let ``a guard does not request an enumerator for integers`` guard =
    // Arrange.
    let items = ExplosiveEnumerable.CreateNotExplosive([ 1..3 ])

    // Act.
    check guard items (nameof items)

    // Assert.
    CustomAssert.True(items.VerifyNoIterationsNoGetEnumeratorCalls())

[<Theory>]
[<ClassData(typeof<GuardCases>)>]
let ``a guard does not request an enumerator for optional values`` guard =
    // Arrange.
    let items = ExplosiveEnumerable.CreateNotExplosive([ Some 1; Some 2; None; Some 3 ])

    // Act.
    check guard items (nameof items)

    // Assert.
    CustomAssert.True(items.VerifyNoIterationsNoGetEnumeratorCalls())

[<Fact>]
let ``checkIfNullValue accepts a nonempty F# list`` () =
    // Arrange.
    let items = [ 1..3 ]

    // Act & Assert.
    Throw.checkIfNullValue items (nameof items)
