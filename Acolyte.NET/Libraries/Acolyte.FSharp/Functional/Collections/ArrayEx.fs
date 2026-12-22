/// <summary>
/// Contains additional methods to work with <see cref="Microsoft.FSharp.Collections.Array{T}" />.
/// </summary>
module Acolyte.Functional.Collections.ArrayEx


open Acolyte.Functional

/// <summary>
/// Skips up to the given number of items and returns the rest in a new array.
/// </summary>
/// <remarks>
/// An array with fewer items gives an empty result. Array.skip throws in this case.
/// </remarks>
let public skipSafe count (source: array<'T>) =
    Throw.checkIfNull source (nameof source)

    Array.skip (min count source.Length) source

/// <summary>
/// Returns a new array with the item after the last source element.
/// </summary>
let public appendSingleton item (source: array<'T>) =
    Throw.checkIfNull source (nameof source)

    Array.append source [| item |]
