using Acolyte.PlatformSpecifc;
using Xunit;

namespace Acolyte.Tests.PlatformSpecifc
{
    public sealed class DotNetPlatformHelperTests
    {
        public DotNetPlatformHelperTests()
        {
        }

        [Fact]
        public void GetPlatform_ReportsNet10WithoutLegacyPlatformFlags()
        {
            Assert.Equal(DotNetPlatform.Net10, DotNetPlatformHelper.GetPlatform());
            Assert.True(DotNetPlatformHelper.IsNetX());
            Assert.False(DotNetPlatformHelper.IsNetCore());
            Assert.False(DotNetPlatformHelper.IsNetFramework());
            Assert.False(DotNetPlatformHelper.IsNetStandard());
        }
    }
}
