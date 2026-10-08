namespace CSharpV.Models.Test;

using System.Text.Json.Serialization;

[JsonSerializable(typeof(AssemblyContract))]
internal partial class SampleJsonContext : JsonSerializerContext;
