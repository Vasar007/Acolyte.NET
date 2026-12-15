using System;
using System.IO;

namespace Acolyte.Tests.Helpers.IO
{
    internal sealed class TemporaryDestination : IDisposable
    {
        public string Path { get; }

        private TemporaryDestination(string? content)
        {
            Path = System.IO.Path.GetTempFileName();
            try
            {
                if (content is null)
                {
                    File.Delete(Path);
                }
                else
                {
                    File.WriteAllText(Path, content);
                }
            }
            catch
            {
                File.Delete(Path);
                throw;
            }
        }

        public static TemporaryDestination WithContent(string content) => new(content);

        public static TemporaryDestination Missing() => new(null);

        public void Dispose()
        {
            File.Delete(Path);
        }
    }
}
