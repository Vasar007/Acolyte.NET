open System
open System.Threading.Tasks
open Acolyte.Functional
open Acolyte.Functional.Collections
open Acolyte.Functional.Core
open Acolyte.Linq
open Acolyte.Threading.Tasks

let mutable failures = 0

let check name isPassed =
    if not isPassed then
        failures <- failures + 1
        printfn "FAILED %s" name

check "append" (ListEx.appendSingleton 3 [ 1; 2 ] = [ 1; 2; 3 ])
check "skip" (ListEx.skipSafe 5 [ 1; 2 ] = [] && ArrayEx.skipSafe 1 [| 1; 2 |] = [| 2 |])
check "sequence" (SeqEx.skipSafe 1 [ 1; 2 ] |> Seq.toList = [ 2 ])
check "nullable" (Utils.nullableValueToOption (Nullable 5) = Some 5)
check "cast" (Utils.castAsOption<string> (box "text") = Some "text")

let mapped = Some 2 |> Option.mapAsync (fun value -> async { return value + 1 }) |> Async.RunSynchronously
check "map" (mapped = Some 3)

let bound = Ok 2 |> Result.bindAsync (fun value -> async { return Error(string value) }) |> Async.RunSynchronously
check "bind" (bound = (Error "2": Result<int, string>))

check "C# search" ([ 5; 6 ].IndexOf(6) = 1 && [| 4; 9 |].MinMax() = struct (4, 9))

let late =
    TaskCompletionSource<int>().Task.AwaitWithTimeoutAndFallbackAsync(TimeSpan.FromMilliseconds 5.0, (fun () -> 7)).Result

check "C# timeout" (late = 7)

printfn "%s" (if failures = 0 then "The F# client passed." else $"{failures} checks of the F# client failed.")
exit failures
