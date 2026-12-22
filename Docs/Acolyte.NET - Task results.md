# Map and bind tasks

`mapTask` and `bindTask` require Acolyte.FSharp 4.3 or later.

Open `Acolyte.Functional.Core` to call a function that returns a `Task`
from an `Option` or a `Result`. The standard modules stay available.

```fsharp
open System.Net.Http
open System.Threading
open Acolyte.Functional.Core

let load (client: HttpClient) (token: CancellationToken) (address: string option) =
    address |> Option.mapTask (fun url -> client.GetStringAsync(url, token))
```

Use `mapTask` if the callback returns a plain value.
Use `bindTask` if the callback itself returns an `Option` or a `Result`.
`None` and `Error` skip the callback and complete at once.
For `Async` callbacks, use `mapAsync` and `bindAsync`.

## Failures and cancellation

If the callback throws or its task fails, the returned task fails with the same exception.
A failure never becomes `None` or `Error`.

These functions take no cancellation token. Capture the token in the callback, as in the example.
For `Some` and `Ok`, the callback runs even if the token is already canceled.
Pass the token to the work or call `token.ThrowIfCancellationRequested()` first.
Either way, the returned task becomes canceled with the same token.

The callback starts on the thread and synchronization context of the caller.

## Call the functions from C\#

An F# function needs a converted delegate. For example, `source` is a `FSharpOption<string>` here.

```csharp
using System.Threading.Tasks;
using Microsoft.FSharp.Core;
using FSharpTasks = Acolyte.Functional.Core.Option;

FSharpOption<int> length = await FSharpTasks.mapTask(
    FuncConvert.FromFunc((string text) => Task.FromResult(text.Length)), source);
```
