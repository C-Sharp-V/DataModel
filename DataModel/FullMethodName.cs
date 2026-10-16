namespace CSharpV.Models;

using System.Diagnostics;

/// <summary>
/// Represents the full name of a method.
/// </summary>
/// <param name="Namespace">The namespace qualified name.</param>
/// <param name="TypeName">The type name.</param>
/// <param name="Signature">The method signature, including its name and parameter types.</param>
[DebuggerDisplay("{Namespace,nq}.{TypeName,nq}.{Signature,nq}")]
public record FullMethodName(string Namespace, string TypeName, string Signature)
{
    #region Init
    /// <summary>
    /// Gets the empty instance, with all members set to their default value.
    /// As the value of <see cref="MethodContract.InheritDoc"/>, it means that the documentation is inherited from a method that is not named.
    /// </summary>
    public static FullMethodName Empty { get; } = new(string.Empty, string.Empty, string.Empty);
    #endregion

    #region Properties
    /// <summary>
    /// Gets the namespace qualified name.
    /// </summary>
    public string Namespace { get; init; } = Namespace ?? string.Empty;

    /// <summary>
    /// Gets the type name.
    /// </summary>
    public string TypeName { get; init; } = TypeName ?? string.Empty;

    /// <summary>
    /// Gets the method signature, including its name and parameter types.
    /// </summary>
    public string Signature { get; init; } = Signature ?? string.Empty;
    #endregion
}
