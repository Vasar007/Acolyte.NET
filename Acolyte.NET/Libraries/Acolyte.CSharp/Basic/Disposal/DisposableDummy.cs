namespace Acolyte.Basic.Disposal
{
    /// <summary>
    /// Tracks disposal without releasing any resources.
    /// </summary>
    public sealed class DisposableDummy : Disposable
    {
        /// <summary>
        /// Creates an instance in the undisposed state.
        /// </summary>
        public DisposableDummy()
        {
        }
    }
}
