using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Acolyte.Basic.Laziness;

namespace Acolyte.Basic.Disposal;

/// <summary>
/// Provides asynchronous disposal helpers for optional resources and sequences.
/// </summary>
public static class AsyncDisposableExtensions
{
    /// <summary>
    /// Awaits asynchronous disposal and reports disposal exceptions as trace warnings.
    /// </summary>
    /// <param name="self">The resource to dispose, or <see langword="null" /> to skip disposal.</param>
    /// <returns>A value task that completes after disposal or when there is no work.</returns>
    public static async ValueTask DisposeSafeAsync(this IAsyncDisposable? self)
    {
        try
        {
            if (self is null) return;

            await self.DisposeAsync().ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            DisposableExtensions.ReportFailure(self, ex);
        }
    }

    /// <summary>
    /// Disposes the lazy value only if it exists.
    /// </summary>
    /// <typeparam name="T">The resource type.</typeparam>
    /// <param name="self">The lazy resource. A missing wrapper or value requires no action.</param>
    /// <returns>A value task that completes after disposal or when there is no work.</returns>
    public static async ValueTask DisposeSafeAsync<T>(this Lazy<T>? self)
        where T : IAsyncDisposable?
    {
        if (self is null) return;
        if (!self.IsValueCreated) return;

        await self.Value.DisposeSafeAsync().ConfigureAwait(false);
    }

    /// <summary>
    /// Disposes the current value of a resettable lazy resource.
    /// Prevent concurrent resets and assignments during this call.
    /// </summary>
    /// <typeparam name="T">The resource type.</typeparam>
    /// <param name="self">The lazy resource. A missing wrapper or value requires no action.</param>
    /// <returns>A value task that completes after disposal or when there is no work.</returns>
    public static async ValueTask DisposeSafeAsync<T>(this ResetableLazy<T>? self)
        where T : IAsyncDisposable?
    {
        if (self is null) return;
        if (!self.IsValueCreated) return;

        await self.Value.DisposeSafeAsync().ConfigureAwait(false);
    }

    /// <summary>
    /// Disposes non-null resources in sequence order and continues after disposal errors.
    /// </summary>
    /// <remarks>
    /// Await this call. Between two resources, it returns to the context of the caller, because the next one can belong to its thread.
    /// If the caller blocks this context, the call never ends.
    /// </remarks>
    /// <param name="self">The sequence of resources. A null sequence requires no action.</param>
    /// <returns>A value task that completes after disposal or when there is no work.</returns>
    public static async ValueTask DisposeSafeAsync(this IEnumerable<IAsyncDisposable?>? self)
    {
        if (self is null) return;

        foreach (var obj in self)
        {
            // Keep the context, because the next resource can belong to its thread.
            await obj.DisposeSafeAsync().ConfigureAwait(true);
        }
    }

    // These names are ambiguous for a type with both disposal interfaces. They stay for existing callers.
    /// <inheritdoc cref="DisposeSafeAsync(IAsyncDisposable)" />
    [Obsolete("Use \"Acolyte.Basic.Disposal.AsyncDisposableExtensions.DisposeSafeAsync\" instead. This method will be removed in next major version.", error: false)]
    public static ValueTask DisposeSafe(this IAsyncDisposable? self) => DisposeSafeAsync(self);

    /// <inheritdoc cref="DisposeSafeAsync{T}(Lazy{T})" />
    [Obsolete("Use \"Acolyte.Basic.Disposal.AsyncDisposableExtensions.DisposeSafeAsync\" instead. This method will be removed in next major version.", error: false)]
    public static ValueTask DisposeSafe<T>(this Lazy<T?>? self)
        where T : IAsyncDisposable
    {
        return DisposeSafeAsync(self);
    }

    /// <inheritdoc cref="DisposeSafeAsync{T}(ResetableLazy{T})" />
    [Obsolete("Use \"Acolyte.Basic.Disposal.AsyncDisposableExtensions.DisposeSafeAsync\" instead. This method will be removed in next major version.", error: false)]
    public static ValueTask DisposeSafe<T>(this ResetableLazy<T?>? self)
        where T : IAsyncDisposable
    {
        return DisposeSafeAsync(self);
    }

    /// <inheritdoc cref="DisposeSafeAsync(IEnumerable{IAsyncDisposable})" />
    [Obsolete("Use \"Acolyte.Basic.Disposal.AsyncDisposableExtensions.DisposeSafeAsync\" instead. This method will be removed in next major version.", error: false)]
    public static ValueTask DisposeSafe(this IEnumerable<IAsyncDisposable?>? self) => DisposeSafeAsync(self);
}
