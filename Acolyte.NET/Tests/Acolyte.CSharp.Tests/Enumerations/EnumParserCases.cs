using System;

namespace Acolyte.Tests.Enumerations;

internal enum Small : byte
{
    First = 1,
    Second = 2
}

[Flags]
internal enum Bits
{
    None = 0,
    One = 1,
    Four = 4
}
