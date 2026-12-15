namespace Acolyte.Basic.DateAndTime
{
    /// <summary>
    /// Provides a shared date and time format.
    /// </summary>
    public static class DateTimeHelper
    {
        /// <summary>
        /// Gets the <c>dd/MM/yyyy HH:mm:ss</c> pattern. The current culture determines the date and time separators.
        /// </summary>
        public static string SimpleFormat { get; } = "dd/MM/yyyy HH:mm:ss";
    }
}
