using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Acolyte.Assertions
{
    public static partial class ThrowsExtensions
    {
        internal static void ThrowIfEntryHasNullValue(bool hasNullValue, string paramName)
        {
            if (hasNullValue)
            {
                throw new ArgumentException("An entry has a null value.", paramName);
            }
        }

        /// <summary>
        /// Checks if collection is <see langword="null" /> or empty.
        /// </summary>
        /// <typeparam name="TCollection">A type of <paramref name="collection" />.</typeparam>
        /// <param name="collection">Collection to check.</param>
        /// <param name="paramName">
        /// The name to report in the exception. If omitted, C# supplies the caller expression.
        /// </param>
        /// <param name="assertOnPureValueTypes">
        /// Set this flag to reject a non-nullable value type for <typeparamref name="TCollection" />.
        /// </param>
        /// <returns>
        /// Returns <paramref name="collection" /> without any changes if collection is not
        /// <see langword="null" /> or empty; otherwise throws exception.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="collection" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// The collection is empty, or the flag rejects its type.
        /// </exception>
        [return: NotNull]
        public static TCollection ThrowIfNullOrEmpty<TCollection>(
            [NotNull] this TCollection? collection, string? paramName, bool assertOnPureValueTypes)
            where TCollection : IEnumerable
        {
            collection.ThrowIfNullValue(paramName, assertOnPureValueTypes);

            bool isEmpty = collection is ICollection items
                ? items.Count == 0
                : !collection.AnyNonGeneric();
            if (isEmpty)
            {
                throw new ArgumentException("The collection is empty.", paramName);
            }

            return collection;
        }

        /// <summary>
        /// Rejects a null or empty collection.
        /// By default, the exception names the expression that the caller passed.
        /// </summary>
        [return: NotNull]
        public static TCollection ThrowIfNullOrEmpty<TCollection>(
            [NotNull] this TCollection? collection,
            bool assertOnPureValueTypes,
            [CallerArgumentExpression(nameof(collection))] string? expression = null)
            where TCollection : IEnumerable
        {
            return collection.ThrowIfNullOrEmpty(expression, assertOnPureValueTypes);
        }

        /// <inheritdoc cref="ThrowIfNullOrEmpty{T}(T, string, bool)" path="//summary|//typeparam|//param[@name!='assertOnPureValueTypes']|//returns" />
        /// <exception cref="ArgumentNullException">
        /// The collection is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// The collection is empty.
        /// </exception>
        [return: NotNull]
        public static TCollection ThrowIfNullOrEmpty<TCollection>(
            [NotNull] this TCollection? collection,
            [CallerArgumentExpression(nameof(collection))] string? paramName = null)
            where TCollection : IEnumerable
        {
            return collection.ThrowIfNullOrEmpty(paramName, DefaultAssertOnPureValueTypes);
        }

        /// <summary>
        /// Rejects null items in a collection or null values in an <see cref="IDictionary" />.
        /// </summary>
        /// <typeparam name="TCollection">A type of <paramref name="collection" />.</typeparam>
        /// <param name="collection">Collection to check.</param>
        /// <param name="paramName">
        /// The name to report in the exception. If omitted, C# supplies the caller expression.
        /// </param>
        /// <param name="assertOnPureValueTypes">
        /// Set this flag to reject a non-nullable value type for <typeparamref name="TCollection" />.
        /// </param>
        /// <returns>
        /// Returns <paramref name="collection" /> without any changes if collection does not
        /// contain any <see langword="null" /> items; otherwise throws exception.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="collection" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// The collection contains a null item or dictionary value, or the flag rejects the collection type.
        /// </exception>
        /// <inheritdoc cref="ThrowIfNullValue{T}(T, string, bool)" path="//remarks" />
        [return: NotNull]
        public static TCollection ThrowIfContainsNullValue<TCollection>(
            [NotNull] this TCollection? collection, string? paramName, bool assertOnPureValueTypes)
            where TCollection : IEnumerable
        {
            collection.ThrowIfNullValue(paramName, assertOnPureValueTypes);

            // A subclass can replace the non-generic enumerator or dictionary view.
            if (NullScan<TCollection>.NeverNull && collection.GetType() == typeof(TCollection))
            {
                return collection;
            }

            IEnumerable items = collection is IDictionary dictionary ? dictionary.Values : collection;
            if (items is object?[] array)
            {
                for (int i = 0; i < array.Length; i++)
                {
                    if (array[i] is null) ThrowNullItem(paramName, i);
                }

                return collection;
            }

            int index = -1;
            foreach (var item in items)
            {
                checked
                {
                    ++index;
                }

                if (item is null) ThrowNullItem(paramName, index);
            }

            return collection;
        }

        private static void ThrowNullItem(string? paramName, int index)
        {
            string itemName = paramName is null ? $"index {index}" : $"{paramName}[{index}]";
            throw new ArgumentException($"The item at {itemName} is null.", paramName);
        }

        private static class NullScan<TCollection>
        {
            internal static readonly bool NeverNull = HasNonNullableElements();

            private static bool HasNonNullableElements()
            {
                Type type = typeof(TCollection);
                Type? element;
                if (type.IsSZArray)
                {
                    element = type.GetElementType();
                }
                else if (type.IsGenericType &&
                    (type.GetGenericTypeDefinition() == typeof(List<>) ||
                     type.GetGenericTypeDefinition() == typeof(Dictionary<,>)))
                {
                    element = type.GetGenericArguments()[^1];
                }
                else
                {
                    return false;
                }

                return element is { IsValueType: true } && Nullable.GetUnderlyingType(element) is null;
            }
        }

        /// <summary>
        /// Rejects a null collection, a null item or a null value in an <see cref="IDictionary" />.
        /// By default, the exception names the expression that the caller passed.
        /// </summary>
        [return: NotNull]
        public static TCollection ThrowIfContainsNullValue<TCollection>(
            [NotNull] this TCollection? collection,
            bool assertOnPureValueTypes,
            [CallerArgumentExpression(nameof(collection))] string? expression = null)
            where TCollection : IEnumerable
        {
            return collection.ThrowIfContainsNullValue(expression, assertOnPureValueTypes);
        }

        /// <exception cref="ArgumentNullException">
        /// <paramref name="collection" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// <paramref name="collection" /> contains at least one <see langword="null" /> item.
        /// </exception>
        /// <remarks>
        /// This method calls <see cref="ThrowIfContainsNullValue{T}(T, string, bool)" />
        /// with parameter assertOnPureValueTypes = <see langword="false" />.
        /// </remarks>
        /// <inheritdoc cref="ThrowIfContainsNullValue{T}(T, string, bool)" path="//summary|//typeparam|//param|//returns" />
        [return: NotNull]
        public static TCollection ThrowIfContainsNullValue<TCollection>(
            [NotNull] this TCollection? collection,
            [CallerArgumentExpression(nameof(collection))] string? paramName = null)
            where TCollection : IEnumerable
        {
            return collection.ThrowIfContainsNullValue(paramName, DefaultAssertOnPureValueTypes);
        }

        /// <summary>
        /// Rejects null dictionary values. The flag also rejects non-nullable value types.
        /// </summary>
        /// <param name="collection">
        /// The dictionary to validate.
        /// </param>
        /// <param name="paramName">
        /// The name to report in the exception, or null to leave it unset.
        /// </param>
        /// <param name="assertOnPureValueTypes">
        /// Set this flag to reject a non-nullable value type for <typeparamref name="TValue" />.
        /// </param>
        /// <returns>
        /// The original dictionary.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// The dictionary is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// A value is null, or the flag rejects the value type.
        /// </exception>
        public static Dictionary<TKey, TValue> ThrowIfContainsNullValue<TKey, TValue>(
            [NotNull] this Dictionary<TKey, TValue>? collection,
            string? paramName,
            bool assertOnPureValueTypes)
            where TKey : notnull
        {
            ArgumentNullException.ThrowIfNull(collection, paramName);
            AssertOnPureValueTypes<TValue>(paramName, assertOnPureValueTypes);
            if (default(TValue) is null)
            {
                collection.Values.ThrowIfContainsNullValue(paramName);
            }

            return collection;
        }

        /// <inheritdoc cref="ThrowIfContainsNullValue{TKey, TValue}(Dictionary{TKey, TValue}, string, bool)" path="//summary|//returns|//exception" />
        /// <param name="collection">
        /// The dictionary to validate.
        /// </param>
        /// <param name="assertOnPureValueTypes">
        /// Set this flag to reject a non-nullable value type for <typeparamref name="TValue" />.
        /// </param>
        /// <param name="expression">
        /// The name to report in the exception. By default, C# supplies the caller expression.
        /// </param>
        public static Dictionary<TKey, TValue> ThrowIfContainsNullValue<TKey, TValue>(
            [NotNull] this Dictionary<TKey, TValue>? collection,
            bool assertOnPureValueTypes,
            [CallerArgumentExpression(nameof(collection))] string? expression = null)
            where TKey : notnull
        {
            return collection.ThrowIfContainsNullValue(expression, assertOnPureValueTypes);
        }

        /// <inheritdoc cref="ThrowIfContainsNullValue{TKey, TValue}(Dictionary{TKey, TValue}, string, bool)" />
        [return: NotNull]
        public static IReadOnlyDictionary<TKey, TValue> ThrowIfContainsNullValue<TKey, TValue>(
            [NotNull] this IReadOnlyDictionary<TKey, TValue?>? collection, string? paramName,
            bool assertOnPureValueTypes)
            where TKey : notnull
        {
            ArgumentNullException.ThrowIfNull(collection, paramName);
            AssertOnPureValueTypes<TValue>(paramName, assertOnPureValueTypes);
            if (default(TValue) is null || collection.GetType() != typeof(Dictionary<TKey, TValue>))
            {
                collection.Values.ThrowIfContainsNullValue(paramName);
            }

            // The guard above ruled out null values.
            return collection!;
        }

        /// <summary>
        /// Rejects a null dictionary or a null value in the dictionary.
        /// By default, the exception names the expression that the caller passed.
        /// </summary>
        [return: NotNull]
        public static IReadOnlyDictionary<TKey, TValue> ThrowIfContainsNullValue<TKey, TValue>(
            [NotNull] this IReadOnlyDictionary<TKey, TValue?>? collection,
            bool assertOnPureValueTypes,
            [CallerArgumentExpression(nameof(collection))] string? expression = null)
            where TKey : notnull
        {
            return collection.ThrowIfContainsNullValue(expression, assertOnPureValueTypes);
        }

        /// <inheritdoc cref="ThrowIfContainsNullValue{T}(T, string)" />
        [return: NotNull]
        public static IReadOnlyDictionary<TKey, TValue> ThrowIfContainsNullValue<TKey, TValue>(
            [NotNull] this IReadOnlyDictionary<TKey, TValue?>? collection,
            [CallerArgumentExpression(nameof(collection))] string? paramName = null)
            where TKey : notnull
        {
            return collection.ThrowIfContainsNullValue(paramName, DefaultAssertOnPureValueTypes);
        }

        /// <inheritdoc cref="ThrowIfContainsNullValue{T}(T, string)" path="//*[name() != 'remarks']" />
        [return: NotNull]
        public static TCollection ThrowIfContainsNull<TCollection>(
            [NotNull] this TCollection? collection,
            [CallerArgumentExpression(nameof(collection))] string? paramName = null)
            where TCollection : class, IEnumerable
        {
            return collection.ThrowIfContainsNullValue(paramName);
        }

        /// <inheritdoc cref="ThrowIfContainsNullValue{T}(T, string)" />
        [return: NotNull]
        public static IReadOnlyDictionary<TKey, TValue> ThrowIfContainsNull<TKey, TValue>(
            [NotNull] this IReadOnlyDictionary<TKey, TValue?>? collection,
            [CallerArgumentExpression(nameof(collection))] string? paramName = null)
            where TKey : notnull
            where TValue : class?
        {
            return collection.ThrowIfContainsNullValue(paramName, DefaultAssertOnPureValueTypes);
        }

        private static bool AnyNonGeneric(this IEnumerable source)
        {
            var enumerator = source.GetEnumerator();
            using var disposable = enumerator as IDisposable;
            return enumerator.MoveNext();
        }
    }
}
