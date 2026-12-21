using System;
using System.IO;
using Acolyte.IO;
using Xunit;

namespace Acolyte.Tests.IO;

public sealed class PathHelperTests
{
    private const string Parent = "logs";
    private const string Child = "archive";

    [Fact]
    public void GetParentDirectoryName_FileAndDirectory_ReturnTheImmediateParent()
    {
        string path = Path.Combine("data", Parent, Child);
        char separator = Path.DirectorySeparatorChar;
        Assert.Equal(Parent, PathHelper.GetParentDirectoryName(path));
        Assert.Equal(Parent, PathHelper.GetParentDirectoryName(path + separator));
        Assert.Equal(Parent, PathHelper.GetParentDirectoryName(path + separator + separator));
        Assert.Equal(Parent, PathHelper.GetParentDirectoryName(Parent + separator + separator + Child));
    }

    [Fact]
    public void GetParentDirectoryName_NoNamedParent_ReturnsNull()
    {
        string root = Path.DirectorySeparatorChar.ToString();
        Assert.Null(PathHelper.GetParentDirectoryName(string.Empty));
        Assert.Null(PathHelper.GetParentDirectoryName(Child));
        Assert.Null(PathHelper.GetParentDirectoryName(root));
        Assert.Null(PathHelper.GetParentDirectoryName(root + Child));
    }

    [Fact]
    public void GetParentDirectoryName_RelativeSegments_StayLiteral()
    {
        const string segment = "..";
        Assert.Equal(segment, PathHelper.GetParentDirectoryName(Path.Combine(Parent, segment, Child)));
    }

    [Fact]
    public void GetParentDirectoryName_Backslash_FollowsTheHostPlatform()
    {
        string path = $@"{Parent}\{Child}";
        if (OperatingSystem.IsWindows())
        {
            const string share = @"\\server\share";
            Assert.Equal(Parent, PathHelper.GetParentDirectoryName(path));
            Assert.Equal(Parent, PathHelper.GetParentDirectoryName($@"C:\{path}/"));
            Assert.Equal(Parent, PathHelper.GetParentDirectoryName($@"{share}\{path}"));
            Assert.Null(PathHelper.GetParentDirectoryName(share));
            Assert.Null(PathHelper.GetParentDirectoryName($@"{share}\{Child}"));
            Assert.Null(PathHelper.GetParentDirectoryName(@"C:\"));
            Assert.Null(PathHelper.GetParentDirectoryName($@"C:\{Child}"));
        }
        else
        {
            Assert.Null(PathHelper.GetParentDirectoryName(path));
            Assert.Equal(path, PathHelper.GetParentDirectoryName($"{path}/file"));
        }
    }

    [Fact]
    public void GetParentDirectoryName_Null_ReportsTheParameter()
    {
        // Exercise the runtime guard for callers without nullable analysis.
        Assert.Throws<ArgumentNullException>("path", () => PathHelper.GetParentDirectoryName(null!));
    }
}
