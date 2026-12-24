using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Acolyte.Assertions;

namespace Acolyte.Collections.Concurrent;

/// <summary>
/// Represents a thread-safe set of values.
/// </summary>
/// <remarks>
/// If the other operand of an operation is another <see cref="ConcurrentHashSet{T}" />, the operation copies it before
/// it takes the lock of this set. The operation enumerates any other sequence under the lock. Such a sequence must not
/// wait for a thread that uses this set.
/// </remarks>
/// <typeparam name="T">The type of elements in the set.</typeparam>
public sealed class ConcurrentHashSet<T> :
    ICollection<T>,
    IEnumerable<T>,
    IEnumerable,
    IReadOnlyCollection<T>,
    ISet<T>
{
    #region Private Fields

    private readonly object _lock = new object();

    private readonly HashSet<T> _set;

    #endregion

    #region Public Properties

    /// <summary>
    /// Gets the number of distinct elements at the time of the read.
    /// </summary>
    public int Count
    {
        get
        {
            lock (_lock)
            {
                return _set.Count;
            }
        }
    }

    #endregion

    #region Explicit Properties

    bool ICollection<T>.IsReadOnly => ((ICollection<T>) _set).IsReadOnly;

    #endregion


    #region Constructors

    /// <summary>
    /// Creates an empty set with the default equality comparer.
    /// </summary>
    public ConcurrentHashSet()
    {
        _set = new HashSet<T>();
    }

    /// <summary>
    /// Creates a set from a sequence with the default equality comparer.
    /// </summary>
    /// <param name="collection">The sequence whose distinct elements form the set.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="collection" /> is <see langword="null" />.
    /// </exception>
    public ConcurrentHashSet(IEnumerable<T> collection)
    {
        collection.ThrowIfNull();

        _set = new HashSet<T>(collection);
    }

    /// <summary>
    /// Creates an empty set with a custom equality comparer.
    /// </summary>
    /// <param name="comparer">The comparer that determines whether two elements are equal.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="comparer" /> is <see langword="null" />.
    /// </exception>
    public ConcurrentHashSet(IEqualityComparer<T> comparer)
    {
        comparer.ThrowIfNull();

        _set = new HashSet<T>(comparer);
    }

    /// <summary>
    /// Creates a set from a sequence with a custom equality comparer.
    /// </summary>
    /// <param name="collection">The sequence whose distinct elements form the set.</param>
    /// <param name="comparer">The comparer that determines whether two elements are equal.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="collection" /> or <paramref name="comparer" /> is <see langword="null" />.
    /// </exception>
    public ConcurrentHashSet(IEnumerable<T> collection, IEqualityComparer<T> comparer)
    {
        collection.ThrowIfNull();
        comparer.ThrowIfNull();

        _set = new HashSet<T>(collection, comparer);
    }

    /// <summary>
    /// Creates an empty set with the specified initial capacity.
    /// </summary>
    /// <param name="capacity">The number of elements the set can hold before it needs more space.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="capacity" /> is negative.
    /// </exception>
    public ConcurrentHashSet(int capacity)
    {
        _set = new HashSet<T>(capacity);
    }

    /// <summary>
    /// Creates an empty set with the specified capacity and equality comparer.
    /// </summary>
    /// <param name="capacity">The number of elements the set can hold before it needs more space.</param>
    /// <param name="comparer">The comparer that determines whether two elements are equal.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="capacity" /> is negative.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="comparer" /> is <see langword="null" />.
    /// </exception>
    public ConcurrentHashSet(int capacity, IEqualityComparer<T> comparer)
    {
        capacity.ThrowIfNegative();
        comparer.ThrowIfNull();

        _set = new HashSet<T>(capacity, comparer);
    }

    #endregion

    #region Additional Methods

    /// <summary>
    /// Copies the elements into an array under the set lock.
    /// </summary>
    /// <returns>A snapshot that does not reflect later changes to the set.</returns>
    public T[] ToArray()
    {
        lock (_lock)
        {
            return _set.ToArray();
        }
    }

    /// <summary>
    /// Copies the elements into a list under the set lock.
    /// </summary>
    /// <returns>A snapshot that does not reflect later changes to the set.</returns>
    public List<T> ToList()
    {
        lock (_lock)
        {
            return _set.ToList();
        }
    }

    /// <summary>
    /// Copies the elements into a read-only list under the set lock.
    /// </summary>
    /// <returns>A snapshot that does not reflect later changes to the set.</returns>
    public IReadOnlyList<T> ToReadOnlyList()
    {
        lock (_lock)
        {
            return Linq.EnumerableExtensions.ToReadOnlyList(_set);
        }
    }

    /// <summary>
    /// Copies the elements into a read-only collection under the set lock.
    /// </summary>
    /// <returns>A snapshot that does not reflect later changes to the set.</returns>
    public IReadOnlyCollection<T> ToReadOnlyCollection()
    {
        lock (_lock)
        {
            return Linq.EnumerableExtensions.ToReadOnlyCollection(_set);
        }
    }

    #endregion

    #region ISet<T> Implementation

    /// <summary>
    /// Adds an element if the set does not already contain it.
    /// </summary>
    /// <param name="item">The element to add, which can be <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the call added the element.</returns>
    public bool Add(T? item)
    {
        lock (_lock)
        {
            // HashSet allows to pass null values.
            return _set.Add(item!);
        }
    }

    /// <summary>
    /// Removes every element that also occurs in the supplied sequence.
    /// </summary>
    /// <param name="other">The sequence to examine under the set lock.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="other" /> is <see langword="null" />.
    /// </exception>
    public void ExceptWith(IEnumerable<T> other)
    {
        if (IsEmptyBeside(other, out _)) return;

        IEnumerable<T> source = CopyOtherSet(other);
        lock (_lock)
        {
            _set.ExceptWith(source);
        }
    }

    /// <summary>
    /// Keeps only elements that also occur in the supplied sequence.
    /// </summary>
    /// <param name="other">The sequence to examine under the set lock.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="other" /> is <see langword="null" />.
    /// </exception>
    public void IntersectWith(IEnumerable<T> other)
    {
        if (IsEmptyBeside(other, out _)) return;

        IEnumerable<T> source = CopyOtherSet(other);
        lock (_lock)
        {
            _set.IntersectWith(source);
        }
    }

    /// <summary>
    /// Tests whether this set is a proper subset of the supplied elements.
    /// </summary>
    /// <param name="other">The sequence to examine under the set lock.</param>
    /// <returns><see langword="true" /> if the sequence contains every set element and at least one other element.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="other" /> is <see langword="null" />.
    /// </exception>
    public bool IsProperSubsetOf(IEnumerable<T> other)
    {
        if (IsEmptyBeside(other, out bool isOtherEmpty)) return !isOtherEmpty;

        IEnumerable<T> source = CopyOtherSet(other);
        lock (_lock)
        {
            return _set.IsProperSubsetOf(source);
        }
    }

    /// <summary>
    /// Tests whether this set is a proper superset of the supplied elements.
    /// </summary>
    /// <param name="other">The sequence to examine under the set lock.</param>
    /// <returns><see langword="true" /> if the set contains every sequence element and at least one other element.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="other" /> is <see langword="null" />.
    /// </exception>
    public bool IsProperSupersetOf(IEnumerable<T> other)
    {
        if (IsEmptyBeside(other, out _)) return false;

        IEnumerable<T> source = CopyOtherSet(other);
        lock (_lock)
        {
            return _set.IsProperSupersetOf(source);
        }
    }

    /// <summary>
    /// Tests whether this set is a subset of the supplied elements.
    /// </summary>
    /// <param name="other">The sequence to examine under the set lock.</param>
    /// <returns><see langword="true" /> if the sequence contains every element in this set.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="other" /> is <see langword="null" />.
    /// </exception>
    public bool IsSubsetOf(IEnumerable<T> other)
    {
        if (IsEmptyBeside(other, out _)) return true;

        IEnumerable<T> source = CopyOtherSet(other);
        lock (_lock)
        {
            return _set.IsSubsetOf(source);
        }
    }

    /// <summary>
    /// Tests whether this set is a superset of the supplied elements.
    /// </summary>
    /// <param name="other">The sequence to examine under the set lock.</param>
    /// <returns><see langword="true" /> if the set contains every element in the sequence.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="other" /> is <see langword="null" />.
    /// </exception>
    public bool IsSupersetOf(IEnumerable<T> other)
    {
        IEnumerable<T> source = CopyOtherSet(other);
        lock (_lock)
        {
            return _set.IsSupersetOf(source);
        }
    }

    /// <summary>
    /// Tests whether this set and the sequence share any elements.
    /// </summary>
    /// <param name="other">The sequence to examine under the set lock.</param>
    /// <returns><see langword="true" /> if at least one element belongs to both.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="other" /> is <see langword="null" />.
    /// </exception>
    public bool Overlaps(IEnumerable<T> other)
    {
        if (IsEmptyBeside(other, out _)) return false;

        IEnumerable<T> source = CopyOtherSet(other);
        lock (_lock)
        {
            return _set.Overlaps(source);
        }
    }

    /// <summary>
    /// Compares the distinct elements without regard to order.
    /// </summary>
    /// <param name="other">The sequence to examine under the set lock.</param>
    /// <returns><see langword="true" /> if both collections contain the same distinct elements.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="other" /> is <see langword="null" />.
    /// </exception>
    public bool SetEquals(IEnumerable<T> other)
    {
        if (IsEmptyBeside(other, out bool isOtherEmpty)) return isOtherEmpty;

        IEnumerable<T> source = CopyOtherSet(other);
        lock (_lock)
        {
            return _set.SetEquals(source);
        }
    }

    /// <summary>
    /// Keeps elements that occur in either collection and removes those that occur in both.
    /// </summary>
    /// <param name="other">The sequence to examine under the set lock.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="other" /> is <see langword="null" />.
    /// </exception>
    public void SymmetricExceptWith(IEnumerable<T> other)
    {
        IEnumerable<T> source = CopyOtherSet(other);
        lock (_lock)
        {
            _set.SymmetricExceptWith(source);
        }
    }

    /// <summary>
    /// Adds each element of the supplied sequence that the set does not already contain.
    /// </summary>
    /// <param name="other">The sequence to examine under the set lock.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="other" /> is <see langword="null" />.
    /// </exception>
    public void UnionWith(IEnumerable<T> other)
    {
        IEnumerable<T> source = CopyOtherSet(other);
        lock (_lock)
        {
            _set.UnionWith(source);
        }
    }

    /// <summary>
    /// Adds the distinct elements of a sequence under one lock.
    /// </summary>
    /// <remarks>
    /// If enumeration fails, the set retains the elements it already added.
    /// </remarks>
    /// <param name="values">The sequence to enumerate while the set holds its lock.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="values" /> is <see langword="null" />.
    /// </exception>
    public void AddRange(IEnumerable<T> values)
    {
        values.ThrowIfNull();

        IEnumerable<T> source = CopyOtherSet(values);
        lock (_lock)
        {
            foreach (T value in source)
            {
                _set.Add(value);
            }
        }
    }

    /// <summary>
    /// Removes an element from the set.
    /// </summary>
    /// <param name="item">The element to remove, which can be <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the call removed the element.</returns>
    public bool Remove(T? item)
    {
        lock (_lock)
        {
            // HashSet allows to pass null values.
            return _set.Remove(item!);
        }
    }

    /// <summary>
    /// Removes all elements that satisfy a condition.
    /// </summary>
    /// <param name="match">The predicate to evaluate under the set lock.</param>
    /// <returns>The number of elements removed.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="match" /> is <see langword="null" />.
    /// </exception>
    public int RemoveWhere(Predicate<T> match)
    {
        lock (_lock)
        {
            return _set.RemoveWhere(match);
        }
    }

    /// <summary>
    /// Tests whether an element belongs to the set.
    /// </summary>
    /// <param name="item">The element to find, which can be <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the set contains the element.</returns>
    public bool Contains(T? item)
    {
        lock (_lock)
        {
            // HashSet allows to pass null values.
            return _set.Contains(item!);
        }
    }

    // If this set is empty, the items of the other one do not matter, so a copy has no use.
    private bool IsEmptyBeside(IEnumerable<T> other, out bool isOtherEmpty)
    {
        isOtherEmpty = false;
        if (other is not ConcurrentHashSet<T> set || ReferenceEquals(set, this) || Count > 0) return false;

        isOtherEmpty = set.Count == 0;
        return true;
    }

    // Two sets that read each other must not hold both locks at the same time.
    // The lock is reentrant, so an operation on the set itself needs no copy.
    private IEnumerable<T> CopyOtherSet(IEnumerable<T> other)
    {
        return other is ConcurrentHashSet<T> set && !ReferenceEquals(set, this)
            ? set.ToArray()
            : other;
    }

    #endregion

    #region ICollection<T> Implementation

    /// <summary>
    /// Removes all elements from the set.
    /// </summary>
    public void Clear()
    {
        lock (_lock)
        {
            _set.Clear();
        }
    }

    /// <summary>
    /// Copies all elements into an array under the set lock.
    /// </summary>
    /// <param name="array">The destination array.</param>
    /// <param name="arrayIndex">The zero-based index of the first destination slot.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="array" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="arrayIndex" /> is negative.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// The array has too little space for the set at <paramref name="arrayIndex" />.
    /// </exception>
    public void CopyTo(T[] array, int arrayIndex)
    {
        lock (_lock)
        {
            _set.CopyTo(array, arrayIndex);
        }
    }

    void ICollection<T>.Add(T? item)
    {
        lock (_lock)
        {
            // HashSet allows to pass null values.
            _set.Add(item!);
        }
    }

    #endregion

    #region IEnumerable<T> Implementation

    /// <summary>
    /// Copies the elements under the set lock and releases the lock before iteration.
    /// </summary>
    /// <returns>An enumerator over the copy. Later changes to the set do not affect it.</returns>
    public IEnumerator<T> GetEnumerator()
    {
        lock (_lock)
        {
            // Copy collection content to avoid possible issues during multi-threading.
            var copied = _set.ToList();
            return copied.GetEnumerator();
        }
    }

    #endregion

    #region IEnumerable Implementation

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    #endregion
}
