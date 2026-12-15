using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Acolyte.Assertions;

namespace Acolyte.Reflection
{
    /// <summary>
    /// Reads public instance members of an object.
    /// </summary>
    public static class ReflectionExtensions
    {
        private const BindingFlags PublicInstanceFlags =
            BindingFlags.Instance |
            BindingFlags.Public |
            BindingFlags.FlattenHierarchy;

        /// <inheritdoc cref="EnumeratePublicInstanceFields(object)" />
        [Obsolete("Use \"Acolyte.Reflection.ReflectionExtensions.EnumeratePublicInstanceFields\" instead. This method will be remove in next major version.", error: false)]
        public static IEnumerable<object?> GetPublicInstanceFields(
            this object objectToInspect)
        {
            return objectToInspect.EnumeratePublicInstanceFields();
        }

        /// <summary>
        /// Enumerates the values of public instance fields, including inherited fields.
        /// </summary>
        /// <param name="objectToInspect">The instance that supplies the field values.</param>
        /// <returns>A sequence that reads each field during enumeration.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="objectToInspect" /> is <see langword="null" />.
        /// </exception>
        public static IEnumerable<object?> EnumeratePublicInstanceFields(
            this object objectToInspect)
        {
            objectToInspect.ThrowIfNull(nameof(objectToInspect));

            return objectToInspect
                .GetType()
                .GetFields(PublicInstanceFlags)
                .Select(field => field.GetValue(objectToInspect));
        }

        /// <summary>
        /// Enumerates public instance property values, including inherited properties.
        /// </summary>
        /// <param name="objectToInspect">The instance that supplies the property values.</param>
        /// <returns>A sequence that calls each getter during enumeration.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="objectToInspect" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="TargetParameterCountException">
        /// A property requires index arguments.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// A property has no getter.
        /// </exception>
        /// <exception cref="TargetInvocationException">
        /// A getter throws an exception.
        /// </exception>
        public static IEnumerable<object?> EnumeratePublicInstanceProperties(
            this object objectToInspect)
        {
            objectToInspect.ThrowIfNull(nameof(objectToInspect));

            return objectToInspect
                .GetType()
                .GetProperties(PublicInstanceFlags)
                .Select(field => field.GetValue(objectToInspect));
        }
    }
}
