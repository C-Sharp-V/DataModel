namespace CSharpV.Models;

/// <summary>
/// Represents a precondition of a method.
/// </summary>
/// <param name="Condition">The C# boolean expression that must be true for a call to the method to be valid.</param>
/// <param name="Exception">The full type name of the exception the method throws if the condition is not met.</param>
/// <param name="Description">A user-friendly description of the precondition in plain text.</param>
public record Precondition(string Condition, FullTypeName Exception, string Description);
