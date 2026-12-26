using System;

namespace Acolyte.Tests.Helpers.Stubs.Randomness;

internal sealed class FixedBytesRandom : Random
{
    private readonly byte[] _values;

    public int Calls { get; private set; }

    public FixedBytesRandom(params byte[] values)
    {
        _values = values;
    }

    public override void NextBytes(byte[] buffer)
    {
        Array.Fill(buffer, _values[Calls++]);
    }
}
