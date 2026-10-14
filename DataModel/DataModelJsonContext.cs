namespace CSharpV.Models;

using System.Text.Json.Serialization;

/// <summary>
/// Provides source-generated JSON serialization metadata for every class of the data model.
/// </summary>
[JsonSerializable(typeof(AssemblyContract))]
[JsonSerializable(typeof(FullMethodName))]
[JsonSerializable(typeof(FullTypeName))]
[JsonSerializable(typeof(MethodContract))]
[JsonSerializable(typeof(NamespaceContract))]
[JsonSerializable(typeof(Postcondition))]
[JsonSerializable(typeof(Precondition))]
[JsonSerializable(typeof(TypeContract))]
public partial class DataModelJsonContext : JsonSerializerContext;
