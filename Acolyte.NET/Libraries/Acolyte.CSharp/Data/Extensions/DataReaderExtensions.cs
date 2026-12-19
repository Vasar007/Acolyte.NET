using System;
using System.Data;
using Acolyte.Common.Monads;

namespace Acolyte.Data
{
    /// <summary>
    /// Contains extension methods for <see cref="IDataReader" /> class.
    /// </summary>
    public static class DataReaderExtensions
    {
        #region Get Classes

        /// <summary>
        /// Applies a function to the current reader.
        /// </summary>
        /// <typeparam name="T">The result type.</typeparam>
        /// <param name="dataReader">The reader at the current row.</param>
        /// <param name="reader">The function that reads from the supplied reader.</param>
        /// <returns>The result of the function.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="dataReader" /> or <paramref name="reader" /> is <see langword="null" />.
        /// </exception>
        public static T GetClass<T>(this IDataReader dataReader, Func<IDataReader, T> reader)
        {
            ArgumentNullException.ThrowIfNull(dataReader);
            ArgumentNullException.ThrowIfNull(reader);

            return reader(dataReader);
        }

        /// <summary>
        /// Reads a reference value by column name.
        /// </summary>
        /// <typeparam name="T">The requested reference type.</typeparam>
        /// <param name="dataReader">The reader at the current row.</param>
        /// <param name="name">The column name.</param>
        /// <returns>The column value, or <see langword="null" /> for a database null.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="dataReader" /> or <paramref name="name" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="IndexOutOfRangeException">
        /// The reader cannot find the named column.
        /// </exception>
        /// <exception cref="InvalidCastException">
        /// The column value cannot be cast to the requested type.
        /// </exception>
        public static T? GetClass<T>(this IDataReader dataReader, string name)
            where T : class?
        {
            ArgumentNullException.ThrowIfNull(dataReader);
            ArgumentNullException.ThrowIfNull(name);

            object value = dataReader[name];

            if (value == Convert.DBNull) return null;

            return value.To<T?>();
        }

        /// <summary>
        /// Reads a reference value by column index.
        /// </summary>
        /// <typeparam name="T">The requested reference type.</typeparam>
        /// <param name="dataReader">The reader at the current row.</param>
        /// <param name="index">The zero-based column index.</param>
        /// <returns>The column value, or <see langword="null" /> for a database null.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="dataReader" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="IndexOutOfRangeException">
        /// The column index is outside the current row.
        /// </exception>
        /// <exception cref="InvalidCastException">
        /// The column value cannot be cast to the requested type.
        /// </exception>
        public static T? GetClass<T>(this IDataReader dataReader, int index)
            where T : class?
        {
            ArgumentNullException.ThrowIfNull(dataReader);

            object value = dataReader[index];

            if (value == Convert.DBNull) return null;

            return value.To<T?>();
        }

        #endregion

        #region Get Nullable Value Types

        /// <summary>
        /// Reads a nullable value from the named column.
        /// </summary>
        /// <typeparam name="T">The underlying value type.</typeparam>
        /// <param name="dataReader">The reader at the current row.</param>
        /// <param name="name">The column name.</param>
        /// <returns>The column value, or <see langword="null" /> for a database null.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="dataReader" /> or <paramref name="name" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="IndexOutOfRangeException">
        /// The reader cannot find the named column.
        /// </exception>
        /// <exception cref="InvalidCastException">
        /// The column value cannot be cast to the requested type.
        /// </exception>
        public static T? GetNullable<T>(this IDataReader dataReader, string name)
            where T : struct
        {
            return dataReader.GetNullable<T>(name, defaultValue: null);
        }

        /// <summary>
        /// Reads a named column with a nullable fallback.
        /// </summary>
        /// <typeparam name="T">The underlying value type.</typeparam>
        /// <param name="dataReader">The reader at the current row.</param>
        /// <param name="name">The column name.</param>
        /// <param name="defaultValue">The value to use for a database null.</param>
        /// <returns>The column value, or <paramref name="defaultValue" /> for a database null.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="dataReader" /> or <paramref name="name" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="IndexOutOfRangeException">
        /// The reader cannot find the named column.
        /// </exception>
        /// <exception cref="InvalidCastException">
        /// The column value cannot be cast to the requested type.
        /// </exception>
        public static T? GetNullable<T>(this IDataReader dataReader, string name, T? defaultValue)
            where T : struct
        {
            ArgumentNullException.ThrowIfNull(dataReader);
            ArgumentNullException.ThrowIfNull(name);

            object value = dataReader[name];

            if (value == Convert.DBNull) return defaultValue;

            return value.To<T?>();
        }

        /// <summary>
        /// Reads a named column with a non-nullable fallback.
        /// </summary>
        /// <typeparam name="T">The underlying value type.</typeparam>
        /// <param name="dataReader">The reader at the current row.</param>
        /// <param name="name">The column name.</param>
        /// <param name="defaultValue">The value to use for a database null.</param>
        /// <returns>The column value, or <paramref name="defaultValue" /> for a database null.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="dataReader" /> or <paramref name="name" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="IndexOutOfRangeException">
        /// The reader cannot find the named column.
        /// </exception>
        /// <exception cref="InvalidCastException">
        /// The column value cannot be cast to the requested type.
        /// </exception>
        public static T GetNullable<T>(this IDataReader dataReader, string name, T defaultValue)
            where T : struct
        {
            ArgumentNullException.ThrowIfNull(dataReader);
            ArgumentNullException.ThrowIfNull(name);

            object value = dataReader[name];

            if (value == Convert.DBNull) return defaultValue;

            return value.To<T>();
        }

        #endregion

        #region Get Value Types

        /// <summary>
        /// Reads a required value from the named column.
        /// </summary>
        /// <typeparam name="T">The underlying value type.</typeparam>
        /// <param name="dataReader">The reader at the current row.</param>
        /// <param name="name">The column name.</param>
        /// <returns>The column value as <typeparamref name="T" />.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="dataReader" /> or <paramref name="name" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="IndexOutOfRangeException">
        /// The reader cannot find the named column.
        /// </exception>
        /// <exception cref="InvalidCastException">
        /// The column value cannot be cast to the requested type.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// The column contains a database null.
        /// </exception>
        public static T GetValue<T>(this IDataReader dataReader, string name)
            where T : struct
        {
            ArgumentNullException.ThrowIfNull(dataReader);
            ArgumentNullException.ThrowIfNull(name);

            object value = dataReader[name];
            if (value == Convert.DBNull)
            {
                throw new ArgumentException($"Unexpected DBNull value. Name: '{name}'.");
            }

            return value.To<T>();
        }

        /// <summary>
        /// Reads a named column with a non-nullable fallback.
        /// </summary>
        /// <typeparam name="T">The underlying value type.</typeparam>
        /// <param name="dataReader">The reader at the current row.</param>
        /// <param name="name">The column name.</param>
        /// <param name="defaultValue">The value to use for a database null.</param>
        /// <returns>The column value, or <paramref name="defaultValue" /> for a database null.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="dataReader" /> or <paramref name="name" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="IndexOutOfRangeException">
        /// The reader cannot find the named column.
        /// </exception>
        /// <exception cref="InvalidCastException">
        /// The column value cannot be cast to the requested type.
        /// </exception>
        public static T GetValue<T>(this IDataReader dataReader, string name, T defaultValue)
            where T : struct
        {
            ArgumentNullException.ThrowIfNull(dataReader);
            ArgumentNullException.ThrowIfNull(name);

            object value = dataReader[name];

            if (value == Convert.DBNull) return defaultValue;

            return value.To<T>();
        }

        #endregion

        #region Get Date Time

        /// <summary>
        /// Assigns the specified kind to a date column without converting the time.
        /// </summary>
        /// <param name="dataReader">The reader at the current row.</param>
        /// <param name="name">The column name.</param>
        /// <param name="kind">The time convention to assign to the result.</param>
        /// <returns>The original ticks with the specified date and time kind.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="dataReader" /> or <paramref name="name" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="IndexOutOfRangeException">
        /// The reader cannot find the named column.
        /// </exception>
        /// <exception cref="InvalidCastException">
        /// The column value cannot be cast to the requested type.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// The column contains a database null or <paramref name="kind" /> is invalid.
        /// </exception>
        public static DateTime GetDateTime(this IDataReader dataReader, string name,
            DateTimeKind kind)
        {
            ArgumentNullException.ThrowIfNull(dataReader);
            ArgumentNullException.ThrowIfNull(name);

            return DateTime.SpecifyKind(GetValue<DateTime>(dataReader, name), kind);
        }

        #endregion
    }
}
