namespace Acolyte.Common
{
    /// <summary>
    /// Indicates the outcome of a process.
    /// </summary>
    public enum ExitCode
    {
        /// <summary>
        /// The process succeeded and returns zero.
        /// </summary>
        Success = 0,
        /// <summary>
        /// The process failed and returns minus one.
        /// </summary>
        Fail = -1
    }

    /// <summary>
    /// Provides integer exit codes for use as process return values.
    /// </summary>
    public static class ExitCodes
    {
        /// <summary>
        /// The exit code for success (0).
        /// </summary>
        public const int Success = (int) ExitCode.Success;
        /// <summary>
        /// The exit code for failure (-1).
        /// </summary>
        public const int Fail = (int) ExitCode.Fail;
    }
}
