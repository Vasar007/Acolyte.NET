using System;

namespace Acolyte.Tests.Helpers.Stubs.Randomness
{
    internal sealed class FixedSampleRandom : Random
    {
        private readonly double _sample;

        public FixedSampleRandom(double sample)
        {
            _sample = sample;
        }

        public override double NextDouble() => _sample;
    }
}
