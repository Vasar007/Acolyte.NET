using System;

namespace Acolyte.Functions
{
    /// <summary>
    /// Helper class that provides set of static functions to inverse values.
    /// </summary>
    public static class InverseFunction
    {
        #region Obsolete

        /// <summary>
        /// Gets the negation delegate. Use <see cref="ForInt32"/> in new code.
        /// </summary>
        [Obsolete("Use \"Acolyte.Functions.InverseFunction.ForIntt32\" instead. This property will be removed in next major version.", error: false)]
        public static Func<int, int> Int32 { get; } = x => -x;

        /// <summary>
        /// Gets the negation delegate. Use <see cref="ForInt64"/> in new code.
        /// </summary>
        [Obsolete("Use \"Acolyte.Functions.InverseFunction.ForInt64\" instead. This property will be removed in next major version.", error: false)]
        public static Func<long, long> Int64 { get; } = x => -x;

        /// <summary>
        /// Gets the negation delegate. Use <see cref="ForSingle"/> in new code.
        /// </summary>
        [Obsolete("Use \"Acolyte.Functions.InverseFunction.ForSingle\" instead. This property will be removed in next major version.", error: false)]
        public static Func<float, float> Single { get; } = x => -x;

        /// <summary>
        /// Gets the negation delegate. Use <see cref="ForDouble"/> in new code.
        /// </summary>
        [Obsolete("Use \"Acolyte.Functions.InverseFunction.ForDouble\" instead. This property will be removed in next major version.", error: false)]
        public static Func<double, double> Double { get; } = x => -x;

        /// <summary>
        /// Gets the negation delegate. Use <see cref="ForDecimal"/> in new code.
        /// </summary>
        [Obsolete("Use \"Acolyte.Functions.InverseFunction.ForDecimal\" instead. This property will be removed in next major version.", error: false)]
        public static Func<decimal, decimal> Decimal { get; } = x => -x;

        #endregion

        /// <summary>
        /// Function to inverse <see cref="sbyte" /> values.
        /// </summary>
        public static Func<sbyte, sbyte> ForSByte { get; } = x => (sbyte) -x;

        /// <summary>
        /// Function to inverse <see cref="short" /> values.
        /// </summary>
        public static Func<short, short> ForInt16 { get; } = x => (short) -x;

        /// <summary>
        /// Function to inverse <see cref="int" /> values.
        /// </summary>
        public static Func<int, int> ForInt32 { get; } = x => -x;

        /// <summary>
        /// Function to inverse <see cref="long" /> values.
        /// </summary>
        public static Func<long, long> ForInt64 { get; } = x => -x;

        /// <summary>
        /// Function to inverse <see cref="float" /> values.
        /// </summary>
        public static Func<float, float> ForSingle { get; } = x => -x;

        /// <summary>
        /// Function to inverse <see cref="double" /> values.
        /// </summary>
        public static Func<double, double> ForDouble { get; } = x => -x;

        /// <summary>
        /// Function to inverse <see cref="decimal" /> values.
        /// </summary>
        public static Func<decimal, decimal> ForDecimal { get; } = x => -x;
    }
}
