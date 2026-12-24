using System;
using System.Threading.Tasks;

namespace Acolyte.Basic.Disposal;

/// <summary>
/// A general implementation of the disposable pattern for both managed and unmanaged
/// resources. This class extends <see cref="FinalizingDisposable" /> class for asynchronous
/// cases.<br/>
/// </summary>
/// <remarks>
/// A base class that implements <see cref="IDisposable" />.
/// By implementing <see cref="FinalizingAsyncDisposable" />, you are announcing that
/// instances of this type allocate scarce resources.<br/>
/// See <a href="https://docs.microsoft.com/en-us/dotnet/api/system.idisposable" />.
/// </remarks>
public abstract class FinalizingAsyncDisposable : FinalizingDisposable, IAsyncDisposable
{
    /// <summary>
    /// Default constructor.
    /// </summary>
    protected FinalizingAsyncDisposable()
    {
    }

    #region IDisposable Members

    /// <inheritdoc />
    /// <remarks>
    /// This method is not virtual.
    /// A derived class should not be able to override this method.
    /// </remarks>
    public async ValueTask DisposeAsync()
    {
        // Check to see if Dispose has already been called.
        if (Disposed) return;
        Disposed = true;

        await DisposeAsync(true).ConfigureAwait(false);

        // This object will be cleaned up by the Dispose method.
        // Therefore, you should call GC.SuppressFinalize to
        // take this object off the finalization queue
        // and prevent finalization code for this object
        // from executing a second time.
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Dispose worker method.
    /// </summary>
    /// <remarks>
    /// Release all managed and unmanaged resources here.
    /// <see cref="DisposeAsync()" /> calls this method with <see langword="true" />.
    /// The runtime never calls it. If nobody disposes the object or if this method fails, the finalizer calls
    /// the synchronous <see cref="FinalizingDisposable.Dispose(bool)" /> method with <see langword="false" />.
    /// So keep track of the unmanaged resources that this method already released.
    /// </remarks>
    /// <param name="disposing">Are we disposing? Otherwise we're finalizing.</param>
    protected abstract ValueTask DisposeAsync(bool disposing);

    /// <summary>
    /// Finalizer.
    /// </summary>
    /// <remarks>
    /// This finalizer has no work of its own.
    /// The finalizer of <see cref="FinalizingDisposable" /> calls the synchronous worker method once
    /// if no disposal completed.
    /// Do not provide finalizer in types derived from this class.
    /// </remarks>
    ~FinalizingAsyncDisposable()
    {
        // The finalizer of the base class always runs next and calls Dispose(disposing: false).
        // A call here would release the unmanaged resources twice.
    }

    #endregion
}
