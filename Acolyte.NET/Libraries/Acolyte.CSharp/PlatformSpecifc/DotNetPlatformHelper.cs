namespace Acolyte.PlatformSpecifc
{
    /// <summary>
    /// Reports the target that the library was built for.
    /// </summary>
    public static class DotNetPlatformHelper
    {
        /// <summary>
        /// Tests whether the library targets the .NET Framework.
        /// </summary>
        /// <returns><see langword="false"/> for the .NET 10 build.</returns>
        public static bool IsNetFramework()
        {
            return (GetPlatform() & DotNetPlatform.NetFramework) != 0;
        }

        /// <summary>
        /// Tests whether the library targets .NET Standard.
        /// </summary>
        /// <returns><see langword="false"/> for the .NET 10 build.</returns>
        public static bool IsNetStandard()
        {
            return (GetPlatform() & DotNetPlatform.NetStandard) != 0;
        }

        /// <summary>
        /// Tests whether the library targets .NET Core.
        /// </summary>
        /// <returns><see langword="false"/> for the .NET 10 build.</returns>
        public static bool IsNetCore()
        {
            return (GetPlatform() & DotNetPlatform.NetCore) != 0;
        }

        /// <summary>
        /// Tests whether the library targets .NET 5 or later.
        /// </summary>
        /// <returns><see langword="true"/> for the .NET 10 build.</returns>
        public static bool IsNetX()
        {
            return (GetPlatform() & DotNetPlatform.NetX) != 0;
        }

        /// <summary>
        /// Gets the target of this library build.
        /// </summary>
        /// <returns>The <see cref="DotNetPlatform.Net10"/> flag.</returns>
        public static DotNetPlatform GetPlatform()
        {
            return DotNetPlatform.Net10;
        }
    }
}
