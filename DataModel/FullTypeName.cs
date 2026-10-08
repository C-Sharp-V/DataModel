namespace CSharpV.Models;

/// <summary>
/// Represents the full name of a type.
/// </summary>
public record FullTypeName
{
    #region Init
    /// <summary>
    /// Initializes a new instance of the <see cref="FullTypeName"/> class.
    /// </summary>
    /// <param name="namespace">The namespace qualified name.</param>
    /// <param name="typeName">The type name.</param>
    public FullTypeName(string @namespace, string typeName)
    {
        Namespace = @namespace;
        TypeName = typeName;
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
    #endregion
}
