namespace CSharpV.Models;

/// <summary>
/// Represents a precondition of a method.
/// </summary>
public record Precondition
{
    #region Init
    /// <summary>
    /// Initializes a new instance of the <see cref="Precondition"/> class.
    /// </summary>
    /// <param name="condition">The C# boolean expression that must be true for a call to the method to be valid.</param>
    /// <param name="exception">The full type name of the exception the method throws if the condition is not met.</param>
    /// <param name="description">A user-friendly description of the precondition in plain text.</param>
    public Precondition(string condition, FullTypeName exception, string description)
    {
        Condition = condition;
        Exception = exception;
        Description = description;
    }
    #endregion

    #region Properties
    /// <summary>
    /// Gets the C# boolean expression that must be true for a call to the method to be valid.
    /// </summary>
    public string Condition { get; init; }

    /// <summary>
    /// Gets the full type name of the exception the method throws if the condition is not met.
    /// </summary>
    public FullTypeName Exception { get; init; }

    /// <summary>
    /// Gets a user-friendly description of the precondition in plain text.
    /// </summary>
    public string Description { get; init; }
    #endregion
}
