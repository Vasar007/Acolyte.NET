using System;

namespace Acolyte.Benchmarks.Helpers;

public enum Plain : byte { Zero, One, Two, Three, Four, Five, Six, Seven }

[Flags]
public enum Independent : byte { None = 0, A = 1, B = 2, C = 4, D = 8 }

[Flags]
public enum Overlap : byte { AB = 3, BC = 6, CD = 12 }

public enum Ordinary { One = 1, Seven = 7 }

public enum Sparse : long { One = 1, Seven = 7, Hundred = 100, High = long.MaxValue }

[Flags]
public enum Signed : long { A = 1, B = 2, C = 4, High = long.MinValue }
