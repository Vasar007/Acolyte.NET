using System;
using System.IO;
using Acolyte.Assertions;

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
    /// <param name="path">
    /// The path to read.
    /// </param>
    /// <returns>
    /// The name of the parent directory,
    /// or <see langword="null" /> if the parent is absent or a root.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="path" /> is <see langword="null" />.
    /// </exception>
    public static string? GetParentDirectoryName(string path)
    {
        path.ThrowIfNull();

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
