using System;
using System.Diagnostics.CodeAnalysis;
using Acolyte.Assertions;

namespace Acolyte.Collections
{
    /// <summary>
    /// Extends <see cref="DisposableScope" /> to accept asynchronous resources.
    /// </summary>
    public static class DisposableScopeExtensions
    {
        /// <summary>
        /// Registers a resource immediately. Use <c>await using</c> for asynchronous cleanup.
        /// </summary>
        /// <typeparam name="T">The resource type.</typeparam>
        /// <param name="scope">The scope that takes ownership.</param>
        /// <param name="disposable">The resource to register, or null to skip registration.</param>
        /// <returns>The original argument, including null.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="scope" /> is null.</exception>
        /// <exception cref="ObjectDisposedException">A non-null resource arrived after disposal started.</exception>
        [return: NotNullIfNotNull(nameof(disposable))]
        public static T? Capture<T>(this DisposableScope scope, T? disposable)
            where T : IAsyncDisposable
        {
            scope.ThrowIfNull();
            if (disposable is not null) scope.Register(disposable);
            return disposable;
        }
    }
}
