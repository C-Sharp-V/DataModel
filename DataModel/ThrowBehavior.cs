namespace CSharpV.Models;

using System.Text.Json.Serialization;

/// <summary>
/// Specifies whether a method or an accessor can throw exceptions other than those associated with preconditions.
/// </summary>
[JsonConverter(typeof(EnumJsonConverter<ThrowBehavior>))]
public enum ThrowBehavior
{
    /// <summary>
    /// The contract does not state whether the method or accessor throws exceptions other than those associated with preconditions. If the method or property inherits its documentation, the behavior of the inherited contract applies. Otherwise, the method or accessor may throw other exceptions.
    /// </summary>
    Unspecified = 0,

    /// <summary>
    /// The method or accessor is known not to throw exceptions other than those associated with preconditions.
    /// </summary>
    NoThrow = 1,

    /// <summary>
    /// The method or accessor is stated to throw, or may throw, exceptions other than those associated with preconditions.
    /// </summary>
    MayThrow = 2,
}
