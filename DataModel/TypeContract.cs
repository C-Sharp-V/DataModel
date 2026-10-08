namespace CSharpV.Models;

using System.Collections.Immutable;

/// <summary>
/// Represents the contract of a declaring type.
/// </summary>
public record TypeContract
{
    #region Init
    /// <summary>
    /// Initializes a new instance of the <see cref="TypeContract"/> class.
    /// </summary>
    /// <param name="signature">The declaring type signature, including its namespace and name.</param>
    /// <param name="methods">The list of methods in the declaring type.</param>
    public TypeContract(string signature, ImmutableArray<MethodContract> methods)
    {
        Signature = signature;
        Methods = methods;
    }
    #endregion

    #region Properties
    /// <summary>
    /// Gets the declaring type signature, including its namespace and name.
    /// </summary>
    public string Signature { get; init; }

    /// <summary>
    /// Gets the list of methods in the declaring type.
    /// </summary>
    public ImmutableArray<MethodContract> Methods { get; init; }
    #endregion
}
