using System;
using System.IO;

namespace Acolyte.IO;

/// <summary>
/// Reads path components without access to the file system.
/// </summary>
public static class PathHelper
{
    /// <summary>
    /// Returns the parent directory name, or null if the parent is absent or a root.
    /// Ignores trailing separators and treats dot segments as literal names.
    /// </summary>
    public static string? GetParentDirectoryName(string path)
    {
        ArgumentNullException.ThrowIfNull(path);

        ReadOnlySpan<char> value = path.AsSpan();
        int rootLength = Path.GetPathRoot(value).Length;
        while (value.Length > rootLength && Path.EndsInDirectorySeparator(value))
        {
            value = value[..^1];
        }

        var parent = Path.GetDirectoryName(value);
        return parent.Length <= rootLength ? null : Path.GetFileName(parent).ToString();
    }
}
