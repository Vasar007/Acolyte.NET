using System;
using Acolyte.Common;

namespace Acolyte.Benchmarks.Helpers;

public sealed class Entry : IHaveCreationTime
{
    public DateTime CreationTimeUtc => DateTime.UnixEpoch;
}
