# Read empty and short sequences

`Seq.max` and similar functions throw on an empty sequence.
A call of `Seq.isEmpty` before them can read the source twice. It can repeat a query or lose the first item of a stream.
`SeqEx` gives `None` for an empty source and reads the source once.

The functions in this table require Acolyte.FSharp 4.3 or later.

| Function | Result for a source with items |
| --- | --- |
| `tryMin`, `tryMax` | The first item with the smallest or largest value |
| `tryMinBy`, `tryMaxBy` | The first item with the smallest or largest key |
| `tryAverage`, `tryAverageBy` | The average of the items or of the projected values |
| `tryReduce` | The items combined from first to last |

```fsharp
open Acolyte.Functional.Collections

let slowest (durations: seq<float>) =
    match SeqEx.tryMax durations with
    | Some duration -> $"{duration} ms"
    | None -> "No requests"
```

For a source with items, each function gives the same result as its `Seq` counterpart.
The averages have one limit. If a source has more than `Int32.MaxValue` items, they throw an `OverflowException`.
In C#, convert integers to `double` or `decimal` with `tryAverageBy`. An average of `int` values compiles there but throws a `NotSupportedException`, like `Seq.average`.
If a read, a comparison or your callback throws, the functions still release the source.

## Standard functions

FSharp.Core already covers the other cases.

- Use `Seq.tryHead`, `Seq.tryLast` or `Seq.tryItem` for one position.
- Use `Seq.tryExactlyOne` to accept a single item only.
- Use `Seq.tryFind` or `Seq.tryPick` to search.
- Use `Seq.truncate` to take at most a given number of items.

To drop a prefix that can be longer than the source, use `SeqEx.skipSafe`.
