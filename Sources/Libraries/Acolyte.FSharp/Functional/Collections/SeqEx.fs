/// <summary>
/// Contains additional methods to work with <see cref="Microsoft.FSharp.Collections.seq{T}" />.
/// </summary>
module Acolyte.Functional.Collections.SeqEx

open System.Collections.Generic
open Acolyte.Functional


// Reads at most count items. After the source ends, asks it for nothing more.
let rec private tryAdvance count (enumerator: IEnumerator<'T>) =
    count <= 0 || (enumerator.MoveNext() && tryAdvance (count - 1) enumerator)

/// <summary>
/// Skips up to the given number of items and yields the rest on demand.
/// </summary>
/// <remarks>
/// A source with fewer items gives an empty result. Seq.skip throws in this case.
/// </remarks>
let public skipSafe count (source: seq<'T>) =
    Throw.checkIfNull source (nameof source)

    seq {
        use enumerator = source.GetEnumerator()
        if tryAdvance count enumerator then
            while enumerator.MoveNext() do
                yield enumerator.Current
    }

/// <summary>
/// Yields the source elements on demand, then yields the new item.
/// </summary>
let public appendSingleton item source =
    Throw.checkIfNull source (nameof source)

    Seq.append source (Seq.singleton item)

/// <summary>
/// Combines the items from first to last in one pass. An empty source gives None.
/// </summary>
/// <remarks>
/// For a source with items, the result matches Seq.reduce.
/// </remarks>
let public tryReduce (reduction: 'T -> 'T -> 'T) (source: seq<'T>) =
    Throw.checkIfNull source (nameof source)

    use enumerator = source.GetEnumerator()
    if enumerator.MoveNext() then
        let mutable state = enumerator.Current
        while enumerator.MoveNext() do
            state <- reduction state enumerator.Current
        Some state
    else
        None

/// <summary>
/// Finds the smallest item in one pass. An empty source gives None.
/// </summary>
/// <remarks>
/// For a source with items, the result matches Seq.min.
/// </remarks>
let inline public tryMin (source: seq<'T>) =
    Throw.checkIfNull source (nameof source)

    use enumerator = source.GetEnumerator()
    if enumerator.MoveNext() then
        let mutable min = enumerator.Current
        while enumerator.MoveNext() do
            let current = enumerator.Current
            if current < min then
                min <- current
        Some min
    else
        None

/// <summary>
/// Finds the item with the smallest key in one pass. An empty source gives None.
/// </summary>
/// <remarks>
/// For a source with items, the result matches Seq.minBy. The projection runs once per item.
/// </remarks>
let inline public tryMinBy ([<InlineIfLambda>] projection: 'T -> 'Key) (source: seq<'T>) =
    Throw.checkIfNull source (nameof source)

    use enumerator = source.GetEnumerator()
    if enumerator.MoveNext() then
        let mutable result = enumerator.Current
        let mutable minKey = projection result
        while enumerator.MoveNext() do
            let current = enumerator.Current
            let key = projection current
            if key < minKey then
                result <- current
                minKey <- key
        Some result
    else
        None

/// <summary>
/// Finds the largest item in one pass. An empty source gives None.
/// </summary>
/// <remarks>
/// For a source with items, the result matches Seq.max.
/// </remarks>
let inline public tryMax (source: seq<'T>) =
    Throw.checkIfNull source (nameof source)

    use enumerator = source.GetEnumerator()
    if enumerator.MoveNext() then
        let mutable max = enumerator.Current
        while enumerator.MoveNext() do
            let current = enumerator.Current
            if current > max then
                max <- current
        Some max
    else
        None

/// <summary>
/// Finds the item with the largest key in one pass. An empty source gives None.
/// </summary>
/// <remarks>
/// For a source with items, the result matches Seq.maxBy. The projection runs once per item.
/// </remarks>
let inline public tryMaxBy ([<InlineIfLambda>] projection: 'T -> 'Key) (source: seq<'T>) =
    Throw.checkIfNull source (nameof source)

    use enumerator = source.GetEnumerator()
    if enumerator.MoveNext() then
        let mutable result = enumerator.Current
        let mutable maxKey = projection result
        while enumerator.MoveNext() do
            let current = enumerator.Current
            let key = projection current
            if key > maxKey then
                result <- current
                maxKey <- key
        Some result
    else
        None

/// <summary>
/// Averages the projected values in one pass. An empty source gives None.
/// </summary>
/// <remarks>
/// For a source with 1 to Int32.MaxValue items, the result matches Seq.averageBy.
/// A longer source throws an OverflowException.
/// </remarks>
let inline public tryAverageBy ([<InlineIfLambda>] projection: 'T -> ^U) (source: seq<'T>) =
    Throw.checkIfNull source (nameof source)

    use enumerator = source.GetEnumerator()
    let mutable sum = LanguagePrimitives.GenericZero< ^U>
    let mutable count = 0
    while enumerator.MoveNext() do
        sum <- Checked.(+) sum (projection enumerator.Current)
        count <- Checked.(+) count 1

    if count = 0 then None
    else Some (LanguagePrimitives.DivideByInt sum count)

/// <summary>
/// Averages the items in one pass. An empty source gives None.
/// </summary>
/// <remarks>
/// For a source with 1 to Int32.MaxValue items, the result matches Seq.average.
/// A longer source throws an OverflowException.
/// </remarks>
let inline public tryAverage (source: seq< ^T>) =
    tryAverageBy id source
