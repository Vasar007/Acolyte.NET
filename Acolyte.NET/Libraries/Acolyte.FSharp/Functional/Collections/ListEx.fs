/// <summary>
/// Contains additional methods to work with <see cref="Microsoft.FSharp.Collections.List{T}" />.
/// </summary>
module Acolyte.Functional.Collections.ListEx


open Acolyte.Functional

let rec private drop count (source: list<'T>) =
    match source with
        | _ :: tail when count > 0 -> drop (count - 1) tail
        | _ -> source

/// <summary>
/// Skips up to the given number of items and returns the rest of the same list without a copy.
/// </summary>
/// <remarks>
/// A list with fewer items gives an empty result. List.skip throws in this case.
/// </remarks>
let public skipSafe count (source: list<'T>) =
    Throw.checkIfNullValue source (nameof source)

    drop count source

/// <summary>
/// Returns a new list with the item after the last source element.
/// </summary>
let public appendSingleton item (source: list<'T>) =
    Throw.checkIfNullValue source (nameof source)

    source
        |> SeqEx.appendSingleton item
        |> Seq.toList
