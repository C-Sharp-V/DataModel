namespace CSharpV.Models;

/// <summary>
/// Represents a postcondition of a method.
/// </summary>
/// <param name="Condition">The C# boolean expression that is true when the method returns.</param>
/// <param name="Description">A user-friendly description of the postcondition in plain text.</param>
public record Postcondition(string Condition, string Description);
