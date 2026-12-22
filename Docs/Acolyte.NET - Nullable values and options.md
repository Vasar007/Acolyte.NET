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

With nullable analysis, C# infers `FSharpOption<string?>` from a `string?` argument.
An assignment to `FSharpOption<string>` then gives warning CS8619. Use `var`, or test for `null` first.

```csharp
#nullable enable
using Microsoft.FSharp.Core;

static FSharpOption<string>? ToOption(string? text) =>
    text is null ? null : OptionModule.OfObj(text);
```

## Round trips

A populated value keeps its content in both directions, including `0` and an empty string.
`None` becomes `null` and turns back into `None`.
`Some null` also becomes `null`, so it returns as `None`.

## F# records and unions

C# code can return `null` for an F# record or union, even though F# has no `null` literal for these types.
In F# code, `Option.ofObj` and `Option.toObj` accept them from FSharp.Core 9.

If you must stay on FSharp.Core 8, box the input to test it.

```fsharp
type Person = { Name: string }

let ofClient (person: Person) =
    match box person with
    | null -> None
    | _ -> Some person

let toClient (person: Person option) =
    Option.defaultValue Unchecked.defaultof<Person> person
```

Keep these calls at the boundary because F# 8 does not track a `null` record.
With null checking in F# 9 or later, declare the parameter and match it without `box`.

```fsharp
let ofNullableClient (person: Person | null) =
    match person with
    | null -> None
    | known -> Some known
```

C# can call `OptionModule.OfObj` and `OptionModule.ToObj` for these types with each supported version.

## Acolyte helpers

`Utils.nullableValueToOption` equals `Option.ofNullable`.
`Utils.nullableReferenceToOption` converts each type that has a `null` literal, such as `string`.
