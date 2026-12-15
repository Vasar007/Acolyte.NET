using System;

namespace Acolyte.Functions
{
    /// <summary>
    /// Provides delegates that double numbers.
    /// </summary>
    public static class MultiplyFunction
    {
        /// <summary>
        /// Gets a delegate that doubles a <see langword="int"/> value.
        /// Integer overflow wraps around.
        /// </summary>
        public static Func<int, int> RedoubleInt32 { get; } =
            x => { unchecked { return x * 2; } };
        /// <summary>
        /// Gets a delegate that doubles a <see langword="int"/> value. A null input gives a null result.
        /// Integer overflow wraps around.
        /// </summary>
        public static Func<int?, int?> RedoubleNullableInt32 { get; } =
            x => { unchecked { return x * 2; } };

        /// <summary>
        /// Gets a delegate that doubles a <see langword="long"/> value.
        /// Integer overflow wraps around.
        /// </summary>
        public static Func<long, long> RedoubleInt64 { get; } =
            x => { unchecked { return x * 2L; } };
        /// <summary>
        /// Gets a delegate that doubles a <see langword="long"/> value. A null input gives a null result.
        /// Integer overflow wraps around.
        /// </summary>
        public static Func<long?, long?> RedoubleNullableInt64 { get; } =
            x => { unchecked { return x * 2L; } };

        /// <summary>
        /// Gets a delegate that doubles a <see langword="float"/> value.
        /// </summary>
        public static Func<float, float> RedoubleSingle { get; } =
            x => { unchecked { return x * 2.0F; } };
        /// <summary>
        /// Gets a delegate that doubles a <see langword="float"/> value. A null input gives a null result.
        /// </summary>
        public static Func<float?, float?> RedoubleNullableSingle { get; } =
            x => { unchecked { return x * 2.0F; } };

        /// <summary>
        /// Gets a delegate that doubles a <see langword="double"/> value.
        /// </summary>
        public static Func<double, double> RedoubleDouble { get; } =
            x => { unchecked { return x * 2.0; } };
        /// <summary>
        /// Gets a delegate that doubles a <see langword="double"/> value. A null input gives a null result.
        /// </summary>
        public static Func<double?, double?> RedoubleNullableDouble { get; } =
            x => { unchecked { return x * 2.0; } };

        /// <summary>
        /// Gets a delegate that doubles a <see langword="decimal"/> value.
        /// If the product overflows, the delegate returns the original value.
        /// </summary>
        public static Func<decimal, decimal> RedoubleDecimal { get; } =
        x =>
        {
            // As decimal is not primitive type and has overloads for operators,
            // unchecked does not work.
            // So, I catch exception and return original value if something goes wrong.
            try
            {
                return x * 2.0M;
            }
            catch (OverflowException)
            {
                return x;
            }
        };
        /// <summary>
        /// Gets a delegate that doubles a <see langword="decimal"/> value. A null input gives a null result.
        /// If the product overflows, the delegate returns the original value.
        /// </summary>
        public static Func<decimal?, decimal?> RedoubleNullableDecimal { get; } =
        x =>
        {
            if (!x.HasValue) return null;

            return RedoubleDecimal(x.Value);
        };
    }
}
