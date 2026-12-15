using System;

namespace Acolyte.PlatformSpecifc
{
    /// <summary>
    /// Identifies a target framework or a set of related targets.
    /// </summary>
    [Flags]
    public enum DotNetPlatform : ulong
    {
        /// <summary>
        /// The target framework is unknown.
        /// </summary>
        Unknown = 0,

        /// <summary>
        /// The .NET Framework 1.1 target.
        /// </summary>
        NetFramework11 = 1,
        /// <summary>
        /// The .NET Framework 2.0 target.
        /// </summary>
        NetFramework20 = NetFramework11 << 1,
        /// <summary>
        /// The .NET Framework 3.5 target.
        /// </summary>
        NetFramework35 = NetFramework20 << 1,
        /// <summary>
        /// The .NET Framework 4.0 target.
        /// </summary>
        NetFramework40 = NetFramework35 << 1,
        /// <summary>
        /// The .NET Framework 4.0.3 target.
        /// </summary>
        NetFramework403 = NetFramework40 << 1,
        /// <summary>
        /// The .NET Framework 4.5 target.
        /// </summary>
        NetFramework45 = NetFramework403 << 1,
        /// <summary>
        /// The .NET Framework 4.5.1 target.
        /// </summary>
        NetFramework451 = NetFramework45 << 1,
        /// <summary>
        /// The .NET Framework 4.5.2 target.
        /// </summary>
        NetFramework452 = NetFramework451 << 1,
        /// <summary>
        /// The .NET Framework 4.6 target.
        /// </summary>
        NetFramework46 = NetFramework452 << 1,
        /// <summary>
        /// The .NET Framework 4.6.1 target.
        /// </summary>
        NetFramework461 = NetFramework46 << 1,
        /// <summary>
        /// The .NET Framework 4.6.2 target.
        /// </summary>
        NetFramework462 = NetFramework461 << 1,
        /// <summary>
        /// The .NET Framework 4.7 target.
        /// </summary>
        NetFramework47 = NetFramework462 << 1,
        /// <summary>
        /// The .NET Framework 4.7.1 target.
        /// </summary>
        NetFramework471 = NetFramework47 << 1,
        /// <summary>
        /// The .NET Framework 4.7.2 target.
        /// </summary>
        NetFramework472 = NetFramework471 << 1,
        /// <summary>
        /// The .NET Framework 4.8 target.
        /// </summary>
        NetFramework48 = NetFramework472 << 1,
        /// <summary>
        /// All .NET Framework targets in this enumeration.
        /// </summary>
        NetFramework = NetFramework11 |
                       NetFramework20 |
                       NetFramework35 |
                       NetFramework40 | NetFramework403 |
                       NetFramework45 | NetFramework451 | NetFramework452 |
                       NetFramework46 | NetFramework461 | NetFramework462 |
                       NetFramework47 | NetFramework471 | NetFramework472 |
                       NetFramework48,

        /// <summary>
        /// The .NET Standard 1.0 target.
        /// </summary>
        NetStandard10 = NetFramework48 << 1,
        /// <summary>
        /// The .NET Standard 1.1 target.
        /// </summary>
        NetStandard11 = NetStandard10 << 1,
        /// <summary>
        /// The .NET Standard 1.2 target.
        /// </summary>
        NetStandard12 = NetStandard11 << 1,
        /// <summary>
        /// The .NET Standard 1.3 target.
        /// </summary>
        NetStandard13 = NetStandard12 << 1,
        /// <summary>
        /// The .NET Standard 1.4 target.
        /// </summary>
        NetStandard14 = NetStandard13 << 1,
        /// <summary>
        /// The .NET Standard 1.5 target.
        /// </summary>
        NetStandard15 = NetStandard14 << 1,
        /// <summary>
        /// The .NET Standard 1.6 target.
        /// </summary>
        NetStandard16 = NetStandard15 << 1,
        /// <summary>
        /// The .NET Standard 2.0 target.
        /// </summary>
        NetStandard20 = NetStandard16 << 1,
        /// <summary>
        /// The .NET Standard 2.1 target.
        /// </summary>
        NetStandard21 = NetStandard20 << 1,
        /// <summary>
        /// All .NET Standard targets in this enumeration.
        /// </summary>
        NetStandard = NetStandard10 | NetStandard11 | NetStandard12 | NetStandard13 | NetStandard14 | NetStandard15 | NetStandard16 |
                      NetStandard20 | NetStandard21,

        /// <summary>
        /// The .NET Core 1.0 target.
        /// </summary>
        NetCore10 = NetStandard21 << 1,
        /// <summary>
        /// The .NET Core 1.1 target.
        /// </summary>
        NetCore11 = NetCore10 << 1,
        /// <summary>
        /// The .NET Core 2.0 target.
        /// </summary>
        NetCore20 = NetCore11 << 1,
        /// <summary>
        /// The .NET Core 2.1 target.
        /// </summary>
        NetCore21 = NetCore20 << 1,
        /// <summary>
        /// The .NET Core 2.2 target.
        /// </summary>
        NetCore22 = NetCore21 << 1,
        /// <summary>
        /// The .NET Core 3.0 target.
        /// </summary>
        NetCore30 = NetCore22 << 1,
        /// <summary>
        /// The .NET Core 3.1 target.
        /// </summary>
        NetCore31 = NetCore30 << 1,
        /// <summary>
        /// All .NET Core targets in this enumeration.
        /// </summary>
        NetCore = NetCore10 | NetCore11 |
                  NetCore20 | NetCore21 | NetCore22 |
                  NetCore30 | NetCore31,

        /// <summary>
        /// The .NET 5.0 target.
        /// </summary>
        Net5 = NetCore31 << 1,
        /// <summary>
        /// The .NET 6.0 target.
        /// </summary>
        Net6 = Net5 << 1,
        /// <summary>
        /// The .NET 10.0 target.
        /// </summary>
        Net10 = Net6 << 1,
        /// <summary>
        /// All .NET 5 and later targets in this enumeration.
        /// </summary>
        NetX = Net5 | Net6 | Net10,
    }
}
