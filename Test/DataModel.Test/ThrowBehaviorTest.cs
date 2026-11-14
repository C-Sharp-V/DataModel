namespace CSharpV.Models.Test;

using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using NUnit.Framework;

[TestFixture]
internal class ThrowBehaviorTest
{
    [TestCase(ThrowBehavior.Unspecified, 0)]
    [TestCase(ThrowBehavior.NoThrow, 1)]
    [TestCase(ThrowBehavior.MayThrow, 2)]
    public void TestNumber(ThrowBehavior value, int expected)
        => Assert.That((int)value, Is.EqualTo(expected));

    [Test]
    public void TestConverterReadNullArguments()
    {
        Type NullType = Sample.CreateNull<Type>();
        JsonSerializerOptions NullOptions = Sample.CreateNull<JsonSerializerOptions>();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => ReadNull(NullType, JsonSerializerOptions.Default), Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("typeToConvert"));
        Assert.That(() => ReadNull(typeof(ThrowBehavior), NullOptions), Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("options"));
    }

    private static ThrowBehavior ReadNull(Type typeToConvert, JsonSerializerOptions options)
    {
        JsonConverter<ThrowBehavior> Converter = GetConverter();
        Utf8JsonReader Reader = new("null"u8);
        _ = Reader.Read();

        return Converter.Read(ref Reader, typeToConvert, options);
    }

    private static JsonConverter<ThrowBehavior> GetConverter()
        => JsonSerializerOptions.Default.GetConverter(typeof(ThrowBehavior)) is JsonConverter<ThrowBehavior> Converter
            ? Converter
            : throw new InvalidOperationException("The converter of ThrowBehavior is not found.");
}
