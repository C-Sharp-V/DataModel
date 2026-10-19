namespace CSharpV.Models;

using System;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Linq;

/// <summary>
/// Represents the contract of a method.
/// </summary>
/// <param name="Signature">The method signature, including its name and parameter types.</param>
/// <param name="InheritDoc">The full name of the method whose documentation is inherited, <see cref="FullMethodName.Empty"/> if the documentation is inherited from a method that is not named, or <see langword="null"/> if nothing is inherited.</param>
/// <param name="Preconditions">The list of the method's preconditions.</param>
/// <param name="Postconditions">The list of the method's postconditions.</param>
/// <param name="Exceptions">The list of exceptions the method can throw, other than through its preconditions. It can contain exceptions that are also listed in <paramref name="Preconditions"/>.</param>
/// <param name="NoThrow"><see langword="true"/> if the method is known not to throw exceptions other than those associated with preconditions; otherwise, <see langword="false"/>.</param>
[DebuggerDisplay("{Signature,nq}")]
public record MethodContract(string Signature,
                             FullMethodName? InheritDoc,
                             ImmutableArray<Precondition> Preconditions,
                             ImmutableArray<Postcondition> Postconditions,
                             ImmutableArray<FullTypeName> Exceptions,
                             bool NoThrow)
{
    #region Init
    /// <summary>
    /// Gets the empty instance, with all members set to their default value.
    /// </summary>
    public static MethodContract Empty { get; } = new(string.Empty, InheritDoc: null, [], [], [], NoThrow: false);
    #endregion

    #region Properties
    /// <summary>
    /// Gets the method signature, including its name and parameter types.
    /// </summary>
    public string Signature { get; init; } = Signature ?? string.Empty;

    /// <summary>
    /// Gets the list of the method's preconditions.
    /// </summary>
    public ImmutableArray<Precondition> Preconditions { get; init => field = value.IsDefault ? [] : value; } = Preconditions.IsDefault ? [] : Preconditions;

    /// <summary>
    /// Gets the list of the method's postconditions.
    /// </summary>
    public ImmutableArray<Postcondition> Postconditions { get; init => field = value.IsDefault ? [] : value; } = Postconditions.IsDefault ? [] : Postconditions;

    /// <summary>
    /// Gets the list of exceptions the method can throw, other than through its preconditions. It can contain exceptions that are also listed in <see cref="Preconditions"/>.
    /// </summary>
    public ImmutableArray<FullTypeName> Exceptions { get; init => field = value.IsDefault ? [] : value; } = Exceptions.IsDefault ? [] : Exceptions;
    #endregion

    #region Equality
    /// <inheritdoc/>
    public virtual bool Equals(MethodContract? other)
        => other is not null &&
           EqualityContract == other.EqualityContract &&
           Signature == other.Signature &&
           InheritDoc == other.InheritDoc &&
           Preconditions.SequenceEqual(other.Preconditions) &&
           Postconditions.SequenceEqual(other.Postconditions) &&
           Exceptions.SequenceEqual(other.Exceptions) &&
           NoThrow == other.NoThrow;

    /// <inheritdoc/>
    public override int GetHashCode()
        => HashCode.Combine(EqualityContract,
                            Signature,
                            InheritDoc,
                            SequenceHash.Combine(Preconditions),
                            SequenceHash.Combine(Postconditions),
                            SequenceHash.Combine(Exceptions),
                            NoThrow);
    #endregion
}
