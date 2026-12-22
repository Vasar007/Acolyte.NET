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

The callback must return a task. To wrap the value of that task, use `mapTask`.
If the task already produces another option, use `Option.bindTask`.
If it produces another result with the same error type, use `Result.bindTask`.
`None` and `Error` skip the callback and complete at once.
For `Async` callbacks, use `mapAsync` and `bindAsync`.

## Failures and cancellation

The returned task rethrows the exception of the callback. A failure never becomes `None` or `Error`.
An `OperationCanceledException` cancels the returned task and keeps its token. Any other exception fails it.
Like `let!`, the function takes only the first exception from a task of `Task.WhenAll`. If you need all of them, keep that task and read its `Exception`.

These functions take no cancellation token. Capture the token in the callback, as in the example.
An already canceled token does not stop the callback from running for `Some` and `Ok`.
Only the callback can react to the token, so pass it to the work.
A call of `token.ThrowIfCancellationRequested()` at the start detects only an earlier cancellation.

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
