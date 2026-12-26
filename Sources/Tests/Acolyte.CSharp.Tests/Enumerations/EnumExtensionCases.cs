using System;
using System.ComponentModel;
using Acolyte.Tests.Helpers.Stubs.Enumerations;

namespace Acolyte.Tests.Enumerations;

internal enum Rule
{
    [Description("Any value")]
    Any,

    [Description("Same value")]
    Equals,

    [Description("Order")]
    CompareTo,

    Plain,

    [TranslatedDescription]
    Translated,
}

[Flags]
internal enum SByteFlags : sbyte
{
    One = 1,
    Sign = sbyte.MinValue,
    Both = One | Sign,
}

[Flags]
internal enum Int16Flags : short
{
    One = 1,
    Sign = short.MinValue,
    Both = One | Sign,
}

[Flags]
internal enum Int32Flags
{
    One = 1,
    Sign = int.MinValue,
    Both = One | Sign,
}

[Flags]
internal enum Int64Flags : long
{
    One = 1,
    Sign = long.MinValue,
    Both = One | Sign,
}

[Flags]
internal enum SmallMix : short
{
    One = 1,
    Several = -2,
}

[Flags]
internal enum Letters
{
    None = 0,

    [Description("First letter")]
    A = 1,
    B = 2,
    C = 4,
}

internal enum Levels
{
    Low = -5,
    Zero = 0,
    One = 1,
    AlsoOne = 1,
}

internal enum Nothing
{
}

[Flags]
internal enum Composite
{
    None = 0,
    Both = 3,
}
