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
/// F# records and unions have no null literal, so the compiler rejects them here.
/// For these types, use Option.ofObj from FSharp.Core 9 or later.
/// </remarks>
let public nullableReferenceToOption nullable =
    if isNull nullable then
        None
    else
        Some nullable
