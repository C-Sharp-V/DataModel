namespace CSharpV.Models;

/// <summary>
/// Represents the full name of a method.
/// </summary>
public record FullMethodName
{
    #region Init
    /// <summary>
    /// Initializes a new instance of the <see cref="FullMethodName"/> class.
    /// </summary>
    /// <param name="namespace">The namespace qualified name.</param>
    /// <param name="typeName">The type name.</param>
    /// <param name="signature">The method signature, including its name and parameter types.</param>
    public FullMethodName(string @namespace, string typeName, string signature)
    {
        Namespace = @namespace;
        TypeName = typeName;
        Signature = signature;
    }
    #endregion

    #region Properties
    /// <summary>
    /// Gets the namespace qualified name.
    /// </summary>
    public string Namespace { get; init; }

    /// <summary>
    /// Gets the type name.
    /// </summary>
    public string TypeName { get; init; }

    /// <summary>
    /// Gets the method signature, including its name and parameter types.
    /// </summary>
    public string Signature { get; init; }
    #endregion
}
