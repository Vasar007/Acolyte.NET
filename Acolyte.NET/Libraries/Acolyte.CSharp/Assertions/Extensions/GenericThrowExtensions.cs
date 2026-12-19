using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Acolyte.Assertions
{
    public static partial class ThrowsExtensions
    {
        /// <summary>
        /// Provides <see langword="null" /> check for every object value.
        /// </summary>
        /// <typeparam name="T">Type which extension method will apply to.</typeparam>
        /// <param name="obj">Instance to check.</param>
        /// <param name="paramName">
        /// The name to report in the exception. If omitted, C# supplies the caller expression.
        /// </param>
        /// <param name="assertOnPureValueTypes">
        /// Allows to throw exception if <paramref name="obj" /> value is pure value type
        /// ("pure" means that it is non-nullable type). It can be useful when you do not want to
        /// check "pure" value types. So, using this parameter you can catch assertion during debug
        /// and eliminate redundant checks (because non-nullable value types do not have null
        /// value at all).
        /// </param>
        /// <returns>Returns passed value.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="obj" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// <paramref name="assertOnPureValueTypes"/> is <see langword="true" /> and
        /// type of <paramref name="obj" /> is pure value type.
        /// </exception>
        /// <remarks>
        /// This method does not have any generic type constraints because sometimes it can be used
        /// for nullable value types, or for generic types (including F# code, for example).
        /// In such cases, this restriction removes opportunity to use <see langword="null" /> check.
        /// </remarks>
        [return: NotNull]
        public static T ThrowIfNullValue<T>([NotNull] this T? obj, string? paramName,
            bool assertOnPureValueTypes)
        {
            AssertOnPureValueTypes<T>(paramName, assertOnPureValueTypes);
            ArgumentNullException.ThrowIfNull(obj, paramName);
            return obj;
        }

        /// <summary>
        /// Rejects null and optionally rejects non-nullable value types.
        /// By default, the exception names the expression that the caller passed.
        /// </summary>
        [return: NotNull]
        public static T ThrowIfNullValue<T>(
            [NotNull] this T? obj,
            bool assertOnPureValueTypes,
            [CallerArgumentExpression(nameof(obj))] string? expression = null)
        {
            return obj.ThrowIfNullValue(expression, assertOnPureValueTypes);
        }

        /// <exception cref="ArgumentNullException">
        /// <paramref name="obj" /> is <see langword="null" />.
        /// </exception>
        /// <remarks>
        /// This method calls <see cref="ThrowIfNullValue{T}(T, string, bool)" /> with parameter
        /// assertOnPureValueTypes = <see langword="false" />.
        /// </remarks>
        /// <inheritdoc cref="ThrowIfNullValue{T}(T, string, bool)" path="//summary|//typeparam|//param|//returns" />
        [return: NotNull]
        public static T ThrowIfNullValue<T>(
            [NotNull] this T? obj,
            [CallerArgumentExpression(nameof(obj))] string? paramName = null)
        {
            return obj.ThrowIfNullValue(paramName, assertOnPureValueTypes: false);
        }

        /// <summary>
        /// Provides <see langword="null" /> check for every reference type value.
        /// </summary>
        /// <inheritdoc cref="ThrowIfNullValue{T}(T, string)" path="//*[name() != 'remarks']" />
        [return: NotNull]
        public static T ThrowIfNull<T>(
            [NotNull] this T? obj,
            [CallerArgumentExpression(nameof(obj))] string? paramName = null)
            where T : class?
        {
            ArgumentNullException.ThrowIfNull(obj, paramName);
            return obj;
        }

        /// <summary>
        /// Returns the underlying value or throws if the nullable input has no value.
        /// </summary>
        /// <exception cref="ArgumentNullException">
        /// The input is null.
        /// </exception>
        public static T ThrowIfNull<T>(
            [NotNull] this T? obj,
            [CallerArgumentExpression(nameof(obj))] string? paramName = null)
            where T : struct
        {
            ArgumentNullException.ThrowIfNull(obj, paramName);
            return obj.Value;
        }

        /// <summary>
        /// Provides <see langword="null" /> check for every reference type value.
        /// Use this void guard for tasks in async methods to avoid CS4014.
        /// </summary>
        /// <inheritdoc cref="ThrowIfNull{T}(T, string)" path="//typeparam|//param|//exception" />
        public static void ThrowIfNullDiscard<T>(
            [NotNull] this T? obj,
            [CallerArgumentExpression(nameof(obj))] string? paramName = null)
            where T : class?
        {
            ArgumentNullException.ThrowIfNull(obj, paramName);
        }

        /// <summary>
        /// Checks that value is not out of the specified range. Please, pay attention that lower
        /// and upper bound is included.
        /// </summary>
        /// <typeparam name="T">An type of value and bounds.</typeparam>
        /// <param name="value">An value to check.</param>
        /// <param name="paramName">
        /// The name to report in the exception. If omitted, C# supplies the caller expression.
        /// </param>
        /// <param name="includedLowerBound">An included lower bound of the range.</param>
        /// <param name="includedUpperBound">An included upper bound of the range.</param>
        /// <param name="comparer">A value comparer.</param>
        /// <returns>The original value.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="value" /> is <see langword="null" />. -or-
        /// <paramref name="includedLowerBound" /> is <see langword="null" />. -or-
        /// <paramref name="includedUpperBound" /> is <see langword="null" />. -or-
        /// <paramref name="comparer" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="value" /> is out of the specified range
        /// [<paramref name="includedLowerBound" />, <paramref name="includedUpperBound" />].
        /// </exception>
        /// <exception cref="ArgumentException">
        /// The type <typeparamref name="T" /> does not implement the <see cref="IComparable" /> or
        /// <see cref="IComparable{T}" /> interface.
        /// </exception>
        [return: NotNull]
        public static T ThrowIfValueIsOutOfRange<T>(
            [NotNull] this T value,
            string? paramName,
            [DisallowNull] T includedLowerBound,
            [DisallowNull] T includedUpperBound,
            [DisallowNull] IComparer<T> comparer)
            where T : notnull
        {
            // Disallow null for nullable value types (see next comment).
            ArgumentNullException.ThrowIfNull(value, paramName);
            ArgumentNullException.ThrowIfNull(includedLowerBound);
            ArgumentNullException.ThrowIfNull(includedUpperBound);
            ArgumentNullException.ThrowIfNull(comparer);

            // Be careful to compare nullable values because nullable comparer behaves
            // inconsistently with operators (<, >, <=, >=):
            // https://stackoverflow.com/a/4731337/8581036
            bool isValueLessThanLowerBound = comparer.Compare(value, includedLowerBound) < 0;
            bool isValueGreaterThanUpperBound = comparer.Compare(value, includedUpperBound) > 0;

            if (isValueLessThanLowerBound || isValueGreaterThanUpperBound)
            {
                throw new ArgumentOutOfRangeException(
                    paramName,
                    value,
                    $"Value '{value.ToString()}' of type '{typeof(T).Name}' is out of " +
                    $"range [{includedLowerBound.ToString()}, {includedUpperBound.ToString()}]."
                );
            }

            return value;
        }

        /// <summary>
        /// Checks that value is not out of the specified range with default comparer of type
        /// <typeparamref name="T" />. Please, pay attention that lower and upper bound is included.
        /// </summary>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="value" /> is <see langword="null" />. -or-
        /// <paramref name="includedLowerBound" /> is <see langword="null" />. -or-
        /// <paramref name="includedUpperBound" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="value" /> is out of the specified range
        /// [<paramref name="includedLowerBound" />, <paramref name="includedUpperBound" />].
        /// </exception>
        /// <exception cref="ArgumentException">
        /// The type <typeparamref name="T" /> does not implement the <see cref="IComparable" /> or
        /// <see cref="IComparable{T}" /> interface.
        /// </exception>
        /// <inheritdoc cref="ThrowIfValueIsOutOfRange{T}(T, string, T, T, IComparer{T})" path="//typeparam|//param|//returns" />
        [return: NotNull]
        public static T ThrowIfValueIsOutOfRange<T>(
            [NotNull] this T value,
            string? paramName,
            [DisallowNull] T includedLowerBound,
            [DisallowNull] T includedUpperBound)
            where T : notnull
        {
            return value.ThrowIfValueIsOutOfRange(
                paramName,
                includedLowerBound,
                includedUpperBound,
                Comparer<T>.Default
            );
        }

        /// <summary>
        /// Rejects values outside the inclusive bounds.
        /// By default, the exception names the expression that the caller passed.
        /// </summary>
        /// <remarks>
        /// For three positional string arguments, pass the name first, then the two bounds.
        /// To put the name last, use the named argument <paramref name="expression" />.
        /// </remarks>
        // The by-value overload takes precedence for three positional strings.
        [return: NotNull]
        public static T ThrowIfValueIsOutOfRange<T>(
            [NotNull] this T value,
            [DisallowNull] T includedLowerBound,
            [DisallowNull] T includedUpperBound,
            [CallerArgumentExpression(nameof(value))] in string? expression = null)
            where T : notnull
        {
            return value.ThrowIfValueIsOutOfRange(expression, includedLowerBound, includedUpperBound);
        }

        /// <summary>
        /// Uses the comparer to reject values outside the inclusive bounds.
        /// By default, the exception names the expression that the caller passed.
        /// </summary>
        /// <remarks>
        /// If the value has type <see cref="object" /> and the bounds are strings,
        /// use <c>comparer:</c> so the compiler cannot treat the comparer as a bound.
        /// </remarks>
        [return: NotNull]
        public static T ThrowIfValueIsOutOfRange<T>(
            [NotNull] this T value,
            [DisallowNull] T includedLowerBound,
            [DisallowNull] T includedUpperBound,
            [DisallowNull] IComparer<T> comparer,
            [CallerArgumentExpression(nameof(value))] string? expression = null)
            where T : notnull
        {
            return value.ThrowIfValueIsOutOfRange(expression, includedLowerBound, includedUpperBound, comparer);
        }

        /// <summary>
        /// Returns the number or throws if it is negative.
        /// </summary>
        /// <param name="value">
        /// The number to validate.
        /// </param>
        /// <param name="paramName">
        /// The name to report in the exception. By default, C# supplies the caller expression.
        /// </param>
        /// <returns>
        /// The original number.
        /// </returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// The number is negative.
        /// </exception>
        public static T ThrowIfNegative<T>(
            this T value,
            [CallerArgumentExpression(nameof(value))] string? paramName = null)
            where T : struct, INumberBase<T>
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value, paramName);
            return value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void AssertOnPureValueTypes<T>(string? paramName, bool assertOnPureValueTypes)
        {
            if (assertOnPureValueTypes)
            {
                if (default(T) is not null)
                {
                    var pureValueType = typeof(T);
                    string message =
                        $"The passed parameter is a pure value type" +
                        $" [{pureValueType}] parameter.";

                    throw new ArgumentException(message, paramName);
                }
            }
        }
    }
}
