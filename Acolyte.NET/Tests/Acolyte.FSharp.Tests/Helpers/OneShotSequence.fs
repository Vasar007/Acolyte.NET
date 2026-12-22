namespace Acolyte.Functional.Tests.Helpers

open System
open System.Collections
open System.Collections.Generic

/// Yields the items once. A second enumerator or a read after the end or after disposal fails.
type internal OneShotSequence<'T>(items: 'T list) =
    let mutable remaining = items
    let mutable current = Unchecked.defaultof<'T>
    let mutable enumerators = 0
    let mutable reads = 0
    let mutable disposals = 0
    let mutable ended = false

    /// The number of MoveNext calls, including the one that reports the end.
    member _.Reads = reads

    member _.Disposals = disposals

    interface IEnumerable<'T> with
        member this.GetEnumerator() : IEnumerator<'T> =
            enumerators <- enumerators + 1
            if enumerators > 1 then
                invalidOp "The caller enumerated the source twice."
            this

        member this.GetEnumerator() : IEnumerator =
            (this :> IEnumerable<'T>).GetEnumerator()

    interface IEnumerator<'T> with
        member _.Current : 'T = current
        member _.Current : obj = box current

        member _.MoveNext() =
            if ended || disposals > 0 then
                invalidOp "The caller read the source after its end or disposal."
            reads <- reads + 1
            match remaining with
            | item :: rest ->
                current <- item
                remaining <- rest
                true
            | [] ->
                ended <- true
                false

        member _.Reset() = raise (NotSupportedException())
        member _.Dispose() = disposals <- disposals + 1
