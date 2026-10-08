namespace CSharpV.Models;

/// <summary>
/// Represents the full name of a method.
/// </summary>
/// <param name="Namespace">The namespace qualified name.</param>
/// <param name="TypeName">The type name.</param>
/// <param name="Signature">The method signature, including its name and parameter types.</param>
public record FullMethodName(string Namespace, string TypeName, string Signature);
