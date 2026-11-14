namespace CSharpV.Models;

using System;
using System.Text.Json;
using System.Text.Json.Serialization;

/// <summary>
/// Converts a value of an enum of the data model to or from the name of the value in JSON, and reads <see langword="null"/> as the value whose number is 0.
/// </summary>
/// <typeparam name="TEnum">The type of the enum.</typeparam>
/// <unverified>Only called by the System.Text.Json source generator or through reflection.</unverified>
internal sealed class EnumJsonConverter<TEnum> : JsonConverter<TEnum>
    where TEnum : struct, Enum
{
    #region Init
    private static readonly JsonConverter<TEnum> StringEnumConverter = CreateStringEnumConverter();
    #endregion

    /// <inheritdoc/>
    /// <exception cref="ArgumentNullException"><paramref name="typeToConvert"/> or <paramref name="options"/> is <see langword="null"/>.</exception>
    /// <exception cref="JsonException">The JSON value is not the name or the number of a value of <typeparamref name="TEnum"/>.</exception>
    public override TEnum Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(typeToConvert);
        ArgumentNullException.ThrowIfNull(options);

        // The serializer passes null to converters of value types, and the standard converter rejects it.
        return reader.TokenType == JsonTokenType.Null
            ? default
            : StringEnumConverter.Read(ref reader, typeToConvert, options);
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, TEnum value, JsonSerializerOptions options)
        => StringEnumConverter.Write(writer, value, options);

    // ! The factory always returns a converter of the type it converts.
    private static JsonConverter<TEnum> CreateStringEnumConverter()
        => (new JsonStringEnumConverter<TEnum>().CreateConverter(typeof(TEnum), new JsonSerializerOptions()) as JsonConverter<TEnum>)!;
}
