using System;

namespace Acolyte.Tests.Assertions;

internal enum Plain : byte
{
    First = 1,
    Second = 2,
}

[Flags]
internal enum Options : byte
{
    First = 1,
    Second = 2,
}

[Flags]
internal enum Groups : byte
{
    None = 0,
    FirstPair = 0b011,
    Alias = FirstPair,
    LastPair = 0b110,
    Independent = 0b1000,
}

[Flags]
internal enum ByteFlags : sbyte
{
    First = 1,
    Last = sbyte.MinValue,
    All = -1,
}

[Flags]
internal enum ShortFlags : short
{
    First = 1,
    Last = short.MinValue,
}

[Flags]
internal enum UnsignedShortFlags : ushort
{
    First = 1,
    Last = 1 << 15,
}

[Flags]
internal enum UnsignedIntFlags : uint
{
    First = 1,
    Last = 1U << 31,
}

[Flags]
internal enum SignedFlags : long
{
    First = 1,
    Last = long.MinValue,
}

[Flags]
internal enum UnsignedFlags : ulong
{
    First = 1,
    Last = 1UL << 63,
}
