using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using Acolyte.Basic.Laziness;

namespace Acolyte.Basic.Disposal
{
    /// <summary>
    /// Provides asynchronous disposal helpers for optional resources and sequences.
    /// </summary>
    public static class AsyncDisposableExtensions
    {
        private const string ErrorFormat = "Failed to dispose: {0} \"{1}\"{2}Full call stack:{2}{3}";

        /// <summary>
        /// Awaits asynchronous disposal and reports disposal exceptions as trace warnings.
        /// </summary>
        /// <param name="self">The resource to dispose, or <see langword="null" /> to skip disposal.</param>
        /// <returns>A value task that completes after disposal or when there is no work.</returns>
        public static async ValueTask DisposeSafe(this IAsyncDisposable? self)
        {
            try
            {
                if (self is null) return;

                await self.DisposeAsync();
            }
            catch (ObjectDisposedException ex)
            {
                var stackTrace = new StackTrace(true);
                Trace.TraceWarning(ErrorFormat, ex.Message, self, Environment.NewLine, stackTrace);
            }
            catch (Exception ex)
            {
                var stackTrace = new StackTrace(true);
                Trace.TraceWarning(ErrorFormat, ex.Message, self, Environment.NewLine, stackTrace);
            }
        }

        /// <summary>
        /// Disposes the lazy value only if it exists.
        /// </summary>
        /// <typeparam name="T">The resource type.</typeparam>
        /// <param name="self">The lazy resource. A missing wrapper or value requires no action.</param>
        /// <returns>A value task that completes after disposal or when there is no work.</returns>
        public static async ValueTask DisposeSafe<T>(this Lazy<T?>? self)
            where T : IAsyncDisposable
        {
            if (self is null) return;
            if (!self.IsValueCreated) return;

            await self.Value.DisposeSafe();
        }

        /// <summary>
        /// Disposes the current value of a resettable lazy resource.
        /// Prevent concurrent resets and assignments during this call.
        /// </summary>
        /// <typeparam name="T">The resource type.</typeparam>
        /// <param name="self">The lazy resource. A missing wrapper or value requires no action.</param>
        /// <returns>A value task that completes after disposal or when there is no work.</returns>
        public static async ValueTask DisposeSafe<T>(this ResetableLazy<T?>? self)
            where T : IAsyncDisposable
        {
            if (self is null) return;
            if (!self.IsValueCreated) return;

            await self.Value.DisposeSafe();
        }

        /// <summary>
        /// Disposes non-null resources in sequence order and continues after disposal errors.
        /// </summary>
        /// <param name="self">The sequence of resources. A null sequence requires no action.</param>
        /// <returns>A value task that completes after disposal or when there is no work.</returns>
        public static async ValueTask DisposeSafe(this IEnumerable<IAsyncDisposable?>? self)
        {
            if (self is null) return;

            foreach (var obj in self)
            {
                await obj.DisposeSafe();
            }
        }
    }
}
