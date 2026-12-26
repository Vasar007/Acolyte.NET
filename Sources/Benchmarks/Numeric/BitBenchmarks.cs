using System;
using System.Linq;
using System.Numerics;
using Acolyte.Common.Bits;
using Acolyte.Numeric;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks.Numeric;

[MemoryDiagnoser]
public class BitBenchmarks
{
    private readonly ulong _long = 0x0123456789ABCDEFUL;
    private readonly uint _int = 0x01234567U;
    private readonly ushort _short = 0x0123;
    private readonly BigInteger _big = (BigInteger.One << 200) - 12345;

    [GlobalSetup]
    public void Setup()
    {
        if (LongBytes() != 0xEFCDAB8967452301UL || LongBits() != 0xF7B3D591E6A2C480UL || IntBits() != 0xE6A2C480U ||
            ShortBits() != 0xC480 || BigInteger.Parse("0" + BinaryText(), System.Globalization.NumberStyles.BinaryNumber) != _big ||
            OctalText().Aggregate(BigInteger.Zero, (value, digit) => value * 8 + (digit - '0')) != _big ||
            Reversed() + _big != (BigInteger.One << 256) - 1)
        {
            throw new InvalidOperationException("Unexpected bits.");
        }
    }

    [Benchmark]
    public ulong LongBytes() => _long.ReverseBytes();

    [Benchmark]
    public ulong LongBits() => _long.ReverseBits();

    [Benchmark]
    public uint IntBits() => _int.ReverseBits();

    [Benchmark]
    public ushort ShortBits() => _short.ReverseBits();

    [Benchmark]
    public string BinaryText() => _big.ToBinaryString();

    [Benchmark]
    public string OctalText() => _big.ToOctalString();

    [Benchmark]
    public BigInteger Reversed() => _big.PositiveReverse(32);
}
