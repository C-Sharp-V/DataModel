namespace CSharpV.Models;

using System.Collections.Immutable;

/// <summary>
/// Represents the contract of a method.
/// </summary>
public record MethodContract
{
    #region Init
    /// <summary>
    /// Initializes a new instance of the <see cref="MethodContract"/> class.
    /// </summary>
    /// <param name="signature">The method signature, including its name and parameter types.</param>
    /// <param name="inheritDoc">The full name of the method whose documentation is inherited, or <see langword="null"/> if nothing is inherited.</param>
    /// <param name="preconditions">The list of the method's preconditions.</param>
    /// <param name="postconditions">The list of the method's postconditions.</param>
    /// <param name="exceptions">The list of exceptions the method can throw that are not already listed in <paramref name="preconditions"/>.</param>
    /// <param name="noThrow"><see langword="true"/> if the method is known not to throw exceptions other than those associated with preconditions; otherwise, <see langword="false"/>.</param>
    public MethodContract(string signature,
                          FullMethodName? inheritDoc,
                          ImmutableArray<Precondition> preconditions,
                          ImmutableArray<Postcondition> postconditions,
                          ImmutableArray<FullTypeName> exceptions,
                          bool noThrow)
    {
        Signature = signature;
        InheritDoc = inheritDoc;
        Preconditions = preconditions;
        Postconditions = postconditions;
        Exceptions = exceptions;
        NoThrow = noThrow;
    }
    #endregion

    #region Properties
    /// <summary>
    /// Gets the method signature, including its name and parameter types.
    /// </summary>
    public string Signature { get; init; }

    /// <summary>
    /// Gets the full name of the method whose documentation is inherited, or <see langword="null"/> if nothing is inherited.
    /// </summary>
    public FullMethodName? InheritDoc { get; init; }

    /// <summary>
    /// Gets the list of the method's preconditions.
    /// </summary>
    public ImmutableArray<Precondition> Preconditions { get; init; }

    /// <summary>
    /// Gets the list of the method's postconditions.
    /// </summary>
    public ImmutableArray<Postcondition> Postconditions { get; init; }

    /// <summary>
    /// Gets the list of exceptions the method can throw that are not already listed in <see cref="Preconditions"/>.
    /// </summary>
    public ImmutableArray<FullTypeName> Exceptions { get; init; }

    /// <summary>
    /// Gets a value indicating whether the method is known not to throw exceptions other than those associated with preconditions.
    /// </summary>
    public bool NoThrow { get; init; }
    #endregion
}
