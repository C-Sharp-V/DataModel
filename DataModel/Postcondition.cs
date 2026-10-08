namespace CSharpV.Models;

/// <summary>
/// Represents a postcondition of a method.
/// </summary>
public record Postcondition
{
    #region Init
    /// <summary>
    /// Initializes a new instance of the <see cref="Postcondition"/> class.
    /// </summary>
    /// <param name="condition">The C# boolean expression that is true when the method returns.</param>
    /// <param name="description">A user-friendly description of the postcondition in plain text.</param>
    public Postcondition(string condition, string description)
    {
        Condition = condition;
        Description = description;
    }
    #endregion

    #region Properties
    /// <summary>
    /// Gets the C# boolean expression that is true when the method returns.
    /// </summary>
    public string Condition { get; init; }

    /// <summary>
    /// Gets a user-friendly description of the postcondition in plain text.
    /// </summary>
    public string Description { get; init; }
    #endregion
}
