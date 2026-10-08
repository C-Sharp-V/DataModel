namespace CSharpV.Models;

using System;
using System.Collections.Immutable;

/// <summary>
/// Computes hash codes of collections that are consistent with <c>SequenceEqual</c>.
/// </summary>
internal static class SequenceHash
{
    /// <summary>
    /// Gets a hash code that combines the hash code of each item of a collection, in order.
    /// </summary>
    /// <typeparam name="T">The type of items.</typeparam>
    /// <param name="items">The collection.</param>
    public static int Combine<T>(ImmutableArray<T> items)
    {
        HashCode Hash = default;

        foreach (T Item in items)
            Hash.Add(Item);

        return Hash.ToHashCode();
    }
}
