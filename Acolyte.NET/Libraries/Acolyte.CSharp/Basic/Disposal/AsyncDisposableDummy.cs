namespace Acolyte.Basic.Disposal
{
    /// <summary>
    /// Tracks asynchronous disposal without releasing any resources.
    /// </summary>
    public sealed class AsyncDisposableDummy : AsyncDisposable
    {
        /// <summary>
        /// Creates an instance in the undisposed state.
        /// </summary>
        public AsyncDisposableDummy()
        {
        }
    }
}
