using System;
using System.Collections.Generic;
using System.Diagnostics;
using Acolyte.Basic.Laziness;

namespace Acolyte.Basic.Disposal
{
    /// <summary>
    /// Provides disposal helpers for optional resources and sequences.
    /// </summary>
    public static class DisposableExtensions
    {
        /// <summary>
        /// Disposes the resource and reports disposal exceptions as trace warnings.
        /// </summary>
        /// <param name="self">The resource to dispose, or <see langword="null" /> to skip disposal.</param>
        public static void DisposeSafe(this IDisposable? self)
        {
            try
            {
                self?.Dispose();
            }
            catch (Exception ex)
            {
                ReportFailure(self, ex);
            }
        }

        internal static void ReportFailure(object? resource, Exception error)
        {
            try
            {
                Trace.TraceWarning(
                    $"Failed to dispose: {error.Message} \"{resource?.GetType()}\"{Environment.NewLine}" +
                    $"Full call stack:{Environment.NewLine}{new StackTrace(true)}"
                );
            }
            catch (Exception)
            {
                // A failed warning must not interrupt cleanup of the remaining resources.
            }
        }

        /// <summary>
        /// Disposes the lazy value only if it exists.
        /// </summary>
        /// <typeparam name="T">The resource type.</typeparam>
        /// <param name="self">The lazy resource. A missing wrapper or value requires no action.</param>
        public static void DisposeSafe<T>(this Lazy<T?>? self)
            where T : IDisposable
        {
            if (self is null) return;
            if (!self.IsValueCreated) return;

            self.Value.DisposeSafe();
        }

        /// <summary>
        /// Disposes the current value of a resettable lazy resource.
        /// Prevent concurrent resets and assignments during this call.
        /// </summary>
        /// <typeparam name="T">The resource type.</typeparam>
        /// <param name="self">The lazy resource. A missing wrapper or value requires no action.</param>
        public static void DisposeSafe<T>(this ResetableLazy<T?>? self)
            where T : IDisposable
        {
            if (self is null) return;
            if (!self.IsValueCreated) return;

            self.Value.DisposeSafe();
        }

        /// <summary>
        /// Disposes non-null resources in sequence order and continues after disposal errors.
        /// </summary>
        /// <param name="self">The sequence of resources. A null sequence requires no action.</param>
        public static void DisposeSafe(this IEnumerable<IDisposable?>? self)
        {
            if (self is null) return;

            foreach (var obj in self)
            {
                obj.DisposeSafe();
            }
        }

        /// <summary>
        /// Selects the disposal method for a resource that supports both methods.
        /// </summary>
        /// <remarks>
        /// Exceptions from the selected method propagate to the caller.
        /// </remarks>
        /// <typeparam name="TDisposable">The resource type.</typeparam>
        /// <param name="self">The resource to dispose, or <see langword="null" /> to skip disposal.</param>
        /// <param name="isAsync">Use <see langword="true" /> to await <c>DisposeAsync</c> or <see langword="false" /> to call <c>Dispose</c>.</param>
        /// <returns>A task that represents the selected disposal operation.</returns>
        public static async System.Threading.Tasks.Task DisposeSyncOrAsync<TDisposable>(
            this TDisposable? self, bool isAsync)
            where TDisposable : IDisposable, IAsyncDisposable
        {
            if (self is null)
                return;

            if (isAsync)
            {
                await self.DisposeAsync();
            }
            else
            {
                self.Dispose();
            }
        }
    }
}
