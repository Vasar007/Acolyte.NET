# Dispose resources without exceptions

Import `Acolyte.Basic.Disposal`. The helpers accept null and report a failed disposal as a trace warning.

| Call | Use it for |
| --- | --- |
| `resource.DisposeSafe()` | `IDisposable`, a sequence of resources, `Lazy<T>` and `ResetableLazy<T>` |
| `await resource.DisposeSafeAsync()` | The same forms with `IAsyncDisposable`, since 4.3 |

A lazy resource without a value stays untouched.

## Types with both interfaces

A `Stream` or a `Timer` implements `IDisposable` and `IAsyncDisposable`. The call `stream.DisposeSafe()` is then ambiguous (CS0121).
Use `await stream.DisposeSafeAsync()`. For synchronous disposal, use `((IDisposable) stream).DisposeSafe()`.

## Threads

- Await the asynchronous calls. If you block the thread of a user interface during a sequence, the call can wait forever.
  Between two resources, it returns to this thread, because the next resource can belong to it.
- The base classes, such as `Disposable`, run the cleanup once for calls one after the other.
  Two calls at the same time can run it twice. If several threads can dispose an object, use a lock.
