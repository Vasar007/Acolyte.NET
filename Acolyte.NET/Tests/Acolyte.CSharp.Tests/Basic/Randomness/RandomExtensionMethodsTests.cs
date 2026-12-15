using System;
using System.Collections.Generic;
using Acolyte.Basic.Randomness;
using Xunit;

namespace Acolyte.Tests.Basic.Randomness
{
    public sealed class RandomExtensionMethodsTests
    {
        private const double NearOne = 0.9999999999999999;

        public RandomExtensionMethodsTests()
        {
        }

        #region NextSingle Tests

        [Fact]
        public void NextSingle_ZeroSample_ReturnsLowerBound()
        {
            // Arrange.
            const float min = 3.0F;
            var random = new FixedRandom(0.0);

            // Act.
            float actual = RandomExtensionMethods.NextSingle(random, min, 7.0F);

            // Assert.
            Assert.Equal(min, actual);
        }

        [Fact]
        public void NextSingle_HalfSample_ReturnsNegativeMidpoint()
        {
            // Arrange.
            var random = new FixedRandom(0.5);

            // Act.
            float actual = RandomExtensionMethods.NextSingle(random, -8.0F, -2.0F);

            // Assert.
            Assert.Equal(-5.0F, actual);
        }

        [Fact]
        public void NextSingle_NearOneSample_ReturnsLargestFloatBelowOne()
        {
            // Arrange.
            var random = new FixedRandom(NearOne);

            // Act.
            float actual = RandomExtensionMethods.NextSingle(random);

            // Assert.
            Assert.Equal(0.99999994F, actual);
        }

        [Fact]
        public void NextSingle_MaxValueOnly_ScalesFromZero()
        {
            // Arrange.
            var random = new FixedRandom(0.5);

            // Act.
            float actual = RandomExtensionMethods.NextSingle(random, 2.0F);

            // Assert.
            Assert.Equal(1.0F, actual);
        }

        [Fact]
        public void NextSingle_MaxValueOnly_ExcludesRoundedUpperBound()
        {
            // Arrange.
            var random = new FixedRandom(NearOne);

            // Act.
            float actual = RandomExtensionMethods.NextSingle(random, 2.0F);

            // Assert.
            Assert.Equal(1.9999999F, actual);
        }

        [Fact]
        public void NextSingle_AdjacentNegativeBounds_ReturnsLowerBound()
        {
            // Arrange.
            const float min = -1.0000001F;
            var random = new FixedRandom(NearOne);

            // Act.
            float actual = RandomExtensionMethods.NextSingle(random, min, -1.0F);

            // Assert.
            Assert.Equal(min, actual);
        }

        [Fact]
        public void NextSingle_ZeroUpperBound_ExcludesZero()
        {
            // Arrange.
            const float min = -float.Epsilon;
            var random = new FixedRandom(NearOne);

            // Act.
            float actual = RandomExtensionMethods.NextSingle(random, min, 0.0F);

            // Assert.
            Assert.Equal(min, actual);
        }

        [Fact]
        public void NextSingle_NullRandom_ThrowsArgumentNullException()
        {
            // Arrange.
            var actions = new List<Action>
            {
                () => RandomExtensionMethods.NextSingle(null!),
                () => RandomExtensionMethods.NextSingle(null!, 1.0F),
                () => RandomExtensionMethods.NextSingle(null!, 0.0F, 1.0F),
            };

            // Act & Assert.
            foreach (var action in actions)
            {
                Assert.Throws<ArgumentNullException>("random", action);
            }
        }

        #endregion

        #region NextDouble Tests

        [Fact]
        public void NextDouble_ZeroSample_ReturnsLowerBound()
        {
            // Arrange.
            const double min = 3.0;
            var random = new FixedRandom(0.0);

            // Act.
            double actual = RandomExtensionMethods.NextDouble(random, min, 7.0);

            // Assert.
            Assert.Equal(min, actual);
        }

        [Fact]
        public void NextDouble_MaxValueOnly_ReturnsMidpointFromZero()
        {
            // Arrange.
            var random = new FixedRandom(0.5);

            // Act.
            double actual = RandomExtensionMethods.NextDouble(random, 10.0);

            // Assert.
            Assert.Equal(5.0, actual);
        }

        [Fact]
        public void NextDouble_FullRange_ReturnsFiniteMidpoint()
        {
            // Arrange.
            var random = new FixedRandom(0.5);

            // Act.
            double actual = RandomExtensionMethods.NextDouble(random, double.MinValue, double.MaxValue);

            // Assert.
            Assert.Equal(0.0, actual);
        }

        [Fact]
        public void NextDouble_NearOneSample_ExcludesRoundedUpperBound()
        {
            // Arrange.
            var random = new FixedRandom(NearOne);

            // Act.
            double actual = RandomExtensionMethods.NextDouble(random, 1.0, 2.0);

            // Assert.
            Assert.Equal(1.9999999999999998, actual);
        }

        [Fact]
        public void NextDouble_AdjacentNegativeBounds_ReturnsLowerBound()
        {
            // Arrange.
            const double min = -1.0000000000000002;
            var random = new FixedRandom(NearOne);

            // Act.
            double actual = RandomExtensionMethods.NextDouble(random, min, -1.0);

            // Assert.
            Assert.Equal(min, actual);
        }

        [Fact]
        public void NextDouble_ZeroUpperBound_ExcludesZero()
        {
            // Arrange.
            const double min = -double.Epsilon;
            var random = new FixedRandom(NearOne);

            // Act.
            double actual = RandomExtensionMethods.NextDouble(random, min, 0.0);

            // Assert.
            Assert.Equal(min, actual);
        }

        [Fact]
        public void NextDouble_NullRandom_ThrowsArgumentNullException()
        {
            // Arrange.
            var actions = new List<Action>
            {
                () => RandomExtensionMethods.NextDouble(null!, 1.0),
                () => RandomExtensionMethods.NextDouble(null!, 0.0, 1.0),
            };

            // Act & Assert.
            foreach (var action in actions)
            {
                Assert.Throws<ArgumentNullException>("random", action);
            }
        }

        #endregion

        #region Helper Methods

        private sealed class FixedRandom : Random
        {
            private readonly double _sample;

            public FixedRandom(double sample)
            {
                _sample = sample;
            }

            public override double NextDouble()
            {
                return _sample;
            }
        }

        #endregion
    }
}
