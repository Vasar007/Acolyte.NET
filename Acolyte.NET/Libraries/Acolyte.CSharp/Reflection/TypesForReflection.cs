using System;
using System.Collections.Generic;

namespace Acolyte.Reflection
{
    /// <summary>
    /// Provides type objects for common reflection operations.
    /// </summary>
    public static class TypesForReflection
    {
        /// <summary>
        /// Gets the type of <see langword="object" />.
        /// </summary>
        public static Type Object { get; } = typeof(object);

        /// <summary>
        /// Gets the parameter type for an object passed by reference.
        /// </summary>
        public static Type ObjectRef { get; } = Object.MakeByRefType();

        /// <summary>
        /// Gets the base type of all value types.
        /// </summary>
        public static Type ValueType { get; } = typeof(ValueType);

        /// <summary>
        /// Gets the generic type definition of <c>Nullable&lt;T&gt;</c>.
        /// </summary>
        public static Type Nullable { get; } = typeof(Nullable<>);

        /// <summary>
        /// Gets the generic type definition of <c>List&lt;T&gt;</c>.
        /// </summary>
        public static Type List { get; } = typeof(List<>);

        /// <summary>
        /// Gets the generic type definition of <c>IList&lt;T&gt;</c>.
        /// </summary>
        public static Type IList { get; } = typeof(IList<>);

        /// <summary>
        /// Gets the generic type definition of <c>IReadOnlyCollection&lt;T&gt;</c>.
        /// </summary>
        public static Type IReadOnlyCollection { get; } = typeof(IReadOnlyCollection<>);

        /// <summary>
        /// Gets the generic type definition of <c>IReadOnlyList&lt;T&gt;</c>.
        /// </summary>
        public static Type IReadOnlyList { get; } = typeof(IReadOnlyList<>);

        /// <summary>
        /// Gets the generic type definition of <c>Dictionary&lt;TKey, TValue&gt;</c>.
        /// </summary>
        public static Type Dictionary { get; } = typeof(Dictionary<,>);

        /// <summary>
        /// Gets the generic type definition of <c>IDictionary&lt;TKey, TValue&gt;</c>.
        /// </summary>
        public static Type IDictionary { get; } = typeof(IDictionary<,>);

        /// <summary>
        /// Gets the generic type definition of <c>IReadOnlyDictionary&lt;TKey, TValue&gt;</c>.
        /// </summary>
        public static Type IReadOnlyDictionary { get; } = typeof(IReadOnlyDictionary<,>);

        /// <summary>
        /// Gets the type of a signed 32-bit integer.
        /// </summary>
        public static Type Int32 { get; } = typeof(int);


        private static readonly HashSet<Type> TupleGenericDefinitionsHashSet = new()
        {
            typeof(Tuple<>),
            typeof(Tuple<,>),
            typeof(Tuple<,,>),
            typeof(Tuple<,,,>),
            typeof(Tuple<,,,,>),
            typeof(Tuple<,,,,,>),
            typeof(Tuple<,,,,,,>),
            typeof(Tuple<,,,,,,,>),
        };

        /// <summary>
        /// Lists the generic type definitions for <c>Tuple</c>.
        /// </summary>
        /// <returns>The definitions with one through eight generic parameters.</returns>
        public static IEnumerable<Type> GetTupleGenericDefinitions()
        {
            return TupleGenericDefinitionsHashSet;
        }

        private static readonly HashSet<Type> ValueTupleGenericDefinitionsHashSet = new()
        {
            typeof(ValueTuple<>),
            typeof(ValueTuple<,>),
            typeof(ValueTuple<,,>),
            typeof(ValueTuple<,,,>),
            typeof(ValueTuple<,,,,>),
            typeof(ValueTuple<,,,,,>),
            typeof(ValueTuple<,,,,,,>),
            typeof(ValueTuple<,,,,,,,>),
        };

        /// <summary>
        /// Lists the generic type definitions for <c>ValueTuple</c>.
        /// </summary>
        /// <returns>The definitions with one through eight generic parameters.</returns>
        public static IEnumerable<Type> GetValueTupleGenericDefinitions()
        {
            return ValueTupleGenericDefinitionsHashSet;
        }

        #region Obsolete

        /// <inheritdoc cref="GetTupleGenericDefinitions" />
        [Obsolete("Use \"Acolyte.Reflection.TypesForReflection.GetTupleGenericDefinitions\" instead. This method will be removed in next major version.", error: false)]
        public static IEnumerable<Type> GetTupleGenericDefenitions()
        {
            return GetTupleGenericDefinitions();
        }


        /// <inheritdoc cref="GetTupleGenericDefenitions" />
        [Obsolete("Use \"Acolyte.Reflection.TypesForReflection.GetTupleGenericDefenitions\" instead. This method will be removed in next major version.", error: false)]
        internal static HashSet<Type> GetTupleGenericDefenitionsHashSet()
        {
            return new HashSet<Type>(GetTupleGenericDefenitions());
        }

        /// <inheritdoc cref="GetValueTupleGenericDefinitions" />
        [Obsolete("Use \"Acolyte.Reflection.TypesForReflection.GetValueTupleGenericDefinitions\" instead. This method will be removed in next major version.", error: false)]
        public static IEnumerable<Type> GetValueTupleGenericDefenitions()
        {
            return GetValueTupleGenericDefinitions();
        }

        /// <inheritdoc cref="GetValueTupleGenericDefenitions" />
        [Obsolete("Use \"Acolyte.Reflection.TypesForReflection.GetValueTupleGenericDefinitionsHashSet\" instead. This method will be removed in next major version.", error: false)]
        internal static HashSet<Type> GetValueTupleGenericDefenitionsHashSet()
        {
            return new HashSet<Type>(GetValueTupleGenericDefenitions());
        }

        #endregion
    }
}
