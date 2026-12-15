using System;
using Acolyte.Linq.Expressions;
using Xunit;

namespace Acolyte.Tests.Linq.Expressions
{
    public sealed class ObjectCasterTests
    {
        public ObjectCasterTests()
        {
        }

        [Fact]
        public void CastChecked_AfterUncheckedCast_ShouldStillDetectOverflow()
        {
            // Arrange.
            const int value = 300;

            // Act & Assert.
            Assert.Equal((byte) 44, ObjectCaster.Cast(typeof(byte), value));
            Assert.Throws<OverflowException>(() => ObjectCaster.CastChecked(typeof(byte), value));
        }

        [Fact]
        public void Cast_AfterCheckedCast_ShouldStillWrap()
        {
            // Arrange.
            const int value = 70_000;

            // Act & Assert.
            Assert.Throws<OverflowException>(() => ObjectCaster.CastChecked(typeof(short), value));
            Assert.Equal((short) 4464, ObjectCaster.Cast(typeof(short), value));
        }
    }
}
