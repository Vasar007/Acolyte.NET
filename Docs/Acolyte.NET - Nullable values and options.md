# Nullable values and F# options

C# marks a missing value with `null`. F# prefers `option`.
FSharp.Core already converts between them, so use its functions first.

| From C# to F# | F# | C# |
| --- | --- | --- |
| `int?` | `Option.ofNullable value` | `OptionModule.OfNullable(value)` |
| `string?` | `Option.ofObj text` | `OptionModule.OfObj(text)` |

| From F# to C# | F# | C# |
| --- | --- | --- |
| `int option` | `Option.toNullable value` | `OptionModule.ToNullable(value)` |
| `string option` | `Option.toObj text` | `OptionModule.ToObj(text)` |

In C#, import `Microsoft.FSharp.Core` to use `OptionModule`.

## Round trips

A populated value keeps its content in both directions, including `0` and an empty string.
`None` becomes `null` and turns back into `None`.
`Some null` also becomes `null`, so it returns as `None`.

## F# records and unions

C# code can return `null` for an F# record or union, even though F# has no `null` literal for these types.
From FSharp.Core 9, `Option.ofObj` and `Option.toObj` accept them.

FSharp.Core 8 rejects them at compile time. With Acolyte.FSharp 4.3 or later,
use `Utils.nullableReferenceToOption` for the input.

```fsharp
open Acolyte.Functional

type Person = { Name: string }

let greet (person: Person) =
    match Utils.nullableReferenceToOption person with
    | Some known -> $"Hello, {known.Name}"
    | None -> "Hello"
```

To return a record to C# with FSharp.Core 8, use `Option.defaultValue Unchecked.defaultof<Person>`.
Keep this call at the boundary because the F# compiler does not track the resulting `null`.
