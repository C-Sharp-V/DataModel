namespace CSharpV.Models;

using System;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Linq;

/// <summary>
/// Represents the contract of a declaring type.
/// </summary>
/// <param name="Signature">The declaring type signature, including its namespace and name.</param>
/// <param name="Methods">The list of methods in the declaring type.</param>
[DebuggerDisplay("{Signature,nq}")]
public record TypeContract(string Signature, ImmutableArray<MethodContract> Methods)
{
    #region Init
    /// <summary>
    /// Gets the empty instance, with all members set to their default value.
    /// </summary>
    public static TypeContract Empty { get; } = new(string.Empty, []);
    #endregion

    #region Properties
    /// <summary>
    /// Gets the declaring type signature, including its namespace and name.
    /// </summary>
    public string Signature { get; init; } = Signature ?? string.Empty;

    /// <summary>
    /// Gets the list of methods in the declaring type.
    /// </summary>
    public ImmutableArray<MethodContract> Methods { get; init => field = value.IsDefault ? [] : value; } = Methods.IsDefault ? [] : Methods;
    #endregion

    #region Equality
    /// <inheritdoc/>
    public virtual bool Equals(TypeContract? other)
        => other is not null &&
           EqualityContract == other.EqualityContract &&
           Signature == other.Signature &&
           Methods.SequenceEqual(other.Methods);

    /// <inheritdoc/>
    public override int GetHashCode()
        => HashCode.Combine(EqualityContract, Signature, SequenceHash.Combine(Methods));
    #endregion
}
