using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace DapperLibrary.Model;

/// <summary>
/// Tuple class.
/// </summary>
/// <typeparam name="T1">The type of the 1.</typeparam>
/// <typeparam name="T2">The type of the 2.</typeparam>
/// <seealso cref="System.IComparable" />
[Serializable]
public class Tuple<T1, T2> : IComparable
{
    public Tuple(T1 item1, T2 item2)
    {
        Item1 = item1;
        Item2 = item2;
    }

    /// <summary>
    /// Gets the item1.
    /// </summary>
    /// <value>
    /// The item1.
    /// </value>
    public T1 Item1 { get; }

    /// <summary>
    /// Gets the item2.
    /// </summary>
    /// <value>
    /// The item2.
    /// </value>
    public T2 Item2 { get; }

    /// <summary>
    /// Compares to.
    /// </summary>
    /// <param name="obj">The object.</param>
    /// <returns></returns>
    int IComparable.CompareTo(object obj)
    {
        return CompareTo(obj, Comparer<object>.Default);
    }

    /// <summary>
    /// Determines whether the specified <see cref="System.Object" />, is equal to this instance.
    /// </summary>
    /// <param name="obj">The <see cref="System.Object" /> to compare with this instance.</param>
    /// <returns>
    ///   <c>true</c> if the specified <see cref="System.Object" /> is equal to this instance; otherwise, <c>false</c>.
    /// </returns>
    public override bool Equals(object obj)
    {
        return Equals(obj, EqualityComparer<object>.Default);
    }

    /// <summary>
    /// Returns a hash code for this instance.
    /// </summary>
    /// <returns>
    /// A hash code for this instance, suitable for use in hashing algorithms and data structures like a hash table. 
    /// </returns>
    public override int GetHashCode()
    {
        return GetHashCode(EqualityComparer<object>.Default);
    }

    /// <summary>
    /// Converts to string.
    /// </summary>
    /// <returns>
    /// A <see cref="System.String" /> that represents this instance.
    /// </returns>
    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append("(");
        return ToString(sb);
    }

    /// <summary>
    /// Compares to.
    /// </summary>
    /// <param name="other">The other.</param>
    /// <param name="comparer">The comparer.</param>
    /// <returns></returns>
    /// <exception cref="System.ArgumentException">ArgumentException_TupleIncorrectType - other</exception>
    private int CompareTo(object? other, IComparer comparer)
    {
        if (other == null)
        {
            return 1;
        }

        if (other is not Tuple<T1, T2> tuple)
        {
            throw new ArgumentException("ArgumentException_TupleIncorrectType", nameof(other));
        }

        var num = comparer.Compare(Item1, tuple.Item1);
        return num == 0 ? comparer.Compare(Item2, tuple.Item2) : num;
    }

    /// <summary>
    /// Equals the specified other.
    /// </summary>
    /// <param name="other">The other.</param>
    /// <param name="comparer">The comparer.</param>
    /// <returns></returns>
    private bool Equals(object? other, IEqualityComparer comparer)
    {
        if (other == null)
        {
            return false;
        }

        return other is Tuple<T1, T2> tuple && (comparer.Equals(Item1, tuple.Item1) && comparer.Equals(Item2, tuple.Item2));
    }

    /// <summary>
    /// Returns a hash code for this instance.
    /// </summary>
    /// <param name="comparer">The comparer.</param>
    /// <returns>
    /// A hash code for this instance, suitable for use in hashing algorithms and data structures like a hash table. 
    /// </returns>
    private int GetHashCode(IEqualityComparer comparer)
    {
        return comparer.GetHashCode(Item1) ^ comparer.GetHashCode(Item2);
    }

    /// <summary>
    /// Converts to string.
    /// </summary>
    /// <param name="sb">The sb.</param>
    /// <returns>
    /// A <see cref="System.String" /> that represents this instance.
    /// </returns>
    private string ToString(StringBuilder sb)
    {
        sb.Append(Item1);
        sb.Append(", ");
        sb.Append(Item2);
        sb.Append(")");
        return sb.ToString();
    }
}