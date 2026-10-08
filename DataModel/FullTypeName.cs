namespace CSharpV.Models;

/// <summary>
/// Represents the full name of a type.
/// </summary>
/// <param name="Namespace">The namespace qualified name.</param>
/// <param name="TypeName">The type name.</param>
public record FullTypeName(string Namespace, string TypeName);
