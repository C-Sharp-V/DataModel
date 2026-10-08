namespace CSharpV.Models;

using System.Collections.Immutable;

/// <summary>
/// Represents the contract of a namespace.
/// </summary>
public record NamespaceContract
{
    #region Init
    /// <summary>
    /// Initializes a new instance of the <see cref="NamespaceContract"/> class.
    /// </summary>
    /// <param name="namespace">The namespace qualified name.</param>
    /// <param name="types">The list of declaring types in the namespace.</param>
    public NamespaceContract(string @namespace, ImmutableArray<TypeContract> types)
    {
        Namespace = @namespace;
        Types = types;
    }
    #endregion

    #region Properties
    /// <summary>
    /// Gets the namespace qualified name.
    /// </summary>
    public string Namespace { get; init; }

    /// <summary>
    /// Gets the list of declaring types in the namespace.
    /// </summary>
    public ImmutableArray<TypeContract> Types { get; init; }
    #endregion
}
