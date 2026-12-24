using System.Collections.Generic;

namespace Acolyte.Collections.Comparers;

/// <summary>
/// Allows to invert every object of <see cref="IComparer{T}" /> type.
/// </summary>
/// <typeparam name="T">The type of objects to compare.</typeparam>
public sealed class InverseComparer<T> : IComparer<T>
{
    private readonly IComparer<T> _comparer;


    /// <summary>
    /// Creates a comparer that reverses the order of the supplied comparer.
    /// </summary>
    /// <param name="comparer">The comparer to reverse, or <see langword="null" /> for the default comparer.</param>
    public InverseComparer(
        IComparer<T>? comparer)
    {
        _comparer = comparer ?? Comparer<T>.Default;
    }

    #region IComparer<T> Implementation

    /// <summary>
    /// Reverses the sign of the comparison result for the two objects.
    /// </summary>
    /// <param name="obj1">The first object to compare.</param>
    /// <param name="obj2">The second object to compare.</param>
    /// <returns>The result with the opposite sign, or zero if the objects compare as equal.</returns>
    public int Compare(T? obj1, T? obj2)
    {
        int comparison = _comparer.Compare(obj1, obj2);

        // The negation of the least integer overflows and keeps its sign.
        return comparison == int.MinValue ? int.MaxValue : -comparison;
    }

    #endregion
}
