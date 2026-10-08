namespace CSharpV.Models;

using System.Collections.Immutable;

/// <summary>
/// Represents the contract of an assembly.
/// </summary>
public record AssemblyContract
{
    #region Init
    /// <summary>
    /// Initializes a new instance of the <see cref="AssemblyContract"/> class.
    /// </summary>
    /// <param name="hash">The hash of the documentation file from which this object was created.</param>
    /// <param name="name">The assembly name.</param>
    /// <param name="version">The assembly version.</param>
    /// <param name="namespaces">The list of namespaces in the assembly.</param>
    public AssemblyContract(string hash, string name, string version, ImmutableArray<NamespaceContract> namespaces)
    {
        Hash = hash;
        Name = name;
        Version = version;
        Namespaces = namespaces;
    }
    #endregion

    #region Properties
    /// <summary>
    /// Gets the hash of the documentation file from which this object was created.
    /// </summary>
    public string Hash { get; init; }

    /// <summary>
    /// Gets the assembly name.
    /// </summary>
    public string Name { get; init; }

    /// <summary>
    /// Gets the assembly version.
    /// </summary>
    public string Version { get; init; }

    /// <summary>
    /// Gets the list of namespaces in the assembly.
    /// </summary>
    public ImmutableArray<NamespaceContract> Namespaces { get; init; }
    #endregion
}
