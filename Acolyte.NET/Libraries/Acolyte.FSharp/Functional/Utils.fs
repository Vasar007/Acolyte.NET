/// <summary>
/// Provides useful methods to work with F# values.
/// </summary>
module Acolyte.Functional.Utils

open System


let public castAs<'T when 'T : null> (obj: obj) =
    match obj with
        | :? 'T as res -> res
        | _            -> null

let public castAsOption<'T> (obj: obj) =
    match obj with
        | :? 'T as res -> Some(res)
        | _            -> None

/// <summary>
/// Converts an empty nullable value to None and wraps any other value in Some.
/// </summary>
let public nullableValueToOption (nullable: Nullable<_>) =
    if nullable.HasValue then
        Some nullable.Value
    else
        None

/// <summary>
/// Converts null to None and wraps any other reference in Some.
/// </summary>
/// <remarks>
/// The input can be an F# record or union because C# code can return null for these types.
/// F# stores None and the unit value as null, so both of them give None too.
/// </remarks>
let public nullableReferenceToOption (nullable: 'a when 'a : not struct) =
    if obj.ReferenceEquals(nullable, null) then
        None
    else
        Some nullable
