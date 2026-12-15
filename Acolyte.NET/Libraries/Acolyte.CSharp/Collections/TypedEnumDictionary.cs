using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Acolyte.Common.Monads;

namespace Acolyte.Collections
{
    /// <summary>
    /// Stores enumeration values under keys that identify their types.
    /// </summary>
    /// <remarks>
    /// The generic methods use the enumeration type as the key. Keep each key and value consistent when you use the inherited dictionary methods.
    /// </remarks>
    public class TypedEnumDictionary : Dictionary<Type, Enum>
    {
        #region Constructors

        /// <summary>
        /// Creates an empty dictionary with the default type comparer.
        /// </summary>
        public TypedEnumDictionary()
        {
        }

        /// <summary>
        /// Copies the entries from another dictionary.
        /// </summary>
        /// <param name="dictionary">The dictionary that supplies the initial entries.</param>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="dictionary" /> is <see langword="null" />.
        /// </exception>
        public TypedEnumDictionary(
            IDictionary<Type, Enum> dictionary)
            : base(dictionary)
        {
        }

        /// <summary>
        /// Creates an empty dictionary with a custom type comparer.
        /// </summary>
        /// <param name="comparer">The type comparer, or <see langword="null" /> for the default comparer.</param>
        public TypedEnumDictionary(
            IEqualityComparer<Type> comparer)
           : base(comparer)
        {
        }

        /// <summary>
        /// Creates an empty dictionary with the specified initial capacity.
        /// </summary>
        /// <param name="capacity">The initial number of entries the dictionary can hold without resizing.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="capacity" /> is negative.
        /// </exception>
        public TypedEnumDictionary(
            int capacity)
            : base(capacity)
        {
        }

        /// <summary>
        /// Copies the entries from another dictionary with the specified type comparer.
        /// </summary>
        /// <param name="dictionary">The dictionary that supplies the initial entries.</param>
        /// <param name="comparer">The type comparer, or <see langword="null" /> for the default comparer.</param>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="dictionary" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// The comparer considers two source keys equal.
        /// </exception>
        public TypedEnumDictionary(
            IDictionary<Type, Enum> dictionary,
            IEqualityComparer<Type> comparer)
            : base(dictionary, comparer)
        {
        }

        /// <summary>
        /// Creates an empty dictionary with the specified initial capacity and type comparer.
        /// </summary>
        /// <param name="capacity">The initial number of entries the dictionary can hold without resizing.</param>
        /// <param name="comparer">The type comparer, or <see langword="null" /> for the default comparer.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="capacity" /> is negative.
        /// </exception>
        public TypedEnumDictionary(
            int capacity,
            IEqualityComparer<Type> comparer)
            : base(capacity, comparer)
        {
        }

        /// <summary>
        /// Copies the entries from a sequence with the default type comparer.
        /// </summary>
        /// <param name="collection">The sequence of type and value pairs to copy.</param>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="collection" /> or a key in it is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Two entries have equal keys.
        /// </exception>
        public TypedEnumDictionary(
            IEnumerable<KeyValuePair<Type, Enum>> collection)
           : base(collection)
        {
        }

        /// <summary>
        /// Copies the entries from a sequence with the specified type comparer.
        /// </summary>
        /// <param name="collection">The sequence of type and value pairs to copy.</param>
        /// <param name="comparer">The type comparer, or <see langword="null" /> for the default comparer.</param>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="collection" /> or a key in it is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Two entries have equal keys.
        /// </exception>
        public TypedEnumDictionary(
            IEnumerable<KeyValuePair<Type, Enum>> collection,
            IEqualityComparer<Type> comparer)
            : base(collection, comparer)
        {
        }

        /// <summary>
        /// Initializes the dictionary for legacy formatter deserialization.
        /// </summary>
        /// <param name="info">The serialized dictionary data.</param>
        /// <param name="context">The source and destination context for the data.</param>
        [Obsolete("Formatter-based serialization is obsolete.")]
        protected TypedEnumDictionary(
            SerializationInfo info,
            StreamingContext context)
            : base(info, context)
        {
        }

        #endregion

        /// <summary>
        /// Adds a value under the key for its enumeration type.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type to use as the key.</typeparam>
        /// <param name="enumValue">The value to store.</param>
        /// <exception cref="ArgumentException">
        /// The dictionary already contains the key for <typeparamref name="TEnum" />.
        /// </exception>
        public void Add<TEnum>(TEnum enumValue)
            where TEnum : struct, Enum
        {
            Add(typeof(TEnum), enumValue);
        }

        /// <summary>
        /// Looks up the value for the specified enumeration type.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type to find.</typeparam>
        /// <returns>The stored value as <typeparamref name="TEnum" />.</returns>
        /// <exception cref="KeyNotFoundException">
        /// The dictionary has no entry for <typeparamref name="TEnum" />.
        /// </exception>
        /// <exception cref="InvalidCastException">
        /// The stored value cannot be cast to <typeparamref name="TEnum" />.
        /// </exception>
        public TEnum Get<TEnum>()
            where TEnum : struct, Enum
        {
            Enum value = this[typeof(TEnum)];
            return value.To<TEnum>();
        }

        /// <summary>
        /// Looks up the value for the specified enumeration type or uses its default.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type to find.</typeparam>
        /// <returns>The stored value or, if the key is absent, the zero value of <typeparamref name="TEnum" />.</returns>
        /// <exception cref="InvalidCastException">
        /// The stored value cannot be cast to <typeparamref name="TEnum" />.
        /// </exception>
        public TEnum GetOrDefault<TEnum>()
            where TEnum : struct, Enum
        {
            // "result" will contains found value or default.
            TryGetValue(out TEnum result);
            return result;
        }

        /// <summary>
        /// Distinguishes a missing entry from an entry with the zero value.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type to find.</typeparam>
        /// <param name="value">The stored value, or the zero value of <typeparamref name="TEnum" /> if the key is absent.</param>
        /// <returns><see langword="true" /> if the dictionary contains the key for <typeparamref name="TEnum" />.</returns>
        /// <exception cref="InvalidCastException">
        /// The stored value cannot be cast to <typeparamref name="TEnum" />.
        /// </exception>
        public bool TryGetValue<TEnum>(out TEnum value)
            where TEnum : struct, Enum
        {
            if (TryGetValue(typeof(TEnum), out Enum? result))
            {
                value = result.To<TEnum>();
                return true;
            }

            value = default;
            return false;
        }
    }
}
