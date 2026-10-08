namespace CSharpV.Models.Test;

internal static class Sample
{
    public const string Namespace = "System";
    public const string PreconditionDescription = "The value is not null.";
    public const string PostconditionDescription = "The result is not negative.";
    public const string MethodSignature = "Parse(System.String)";
    public const string TypeSignature = "System.Int32";
    public const string AssemblyName = "System.Runtime";

    // Passing a null literal to Equals is reported as dead code by the analyzers; a null of unknown origin is not.
    public static T? CreateNull<T>()
        where T : class
        => null;

    public static FullTypeName CreateFullTypeName(string typeName = "ArgumentException")
        => new("System", typeName);

    public static FullMethodName CreateFullMethodName(string signature = "Parse(System.String)")
        => new("System", "Int32", signature);

    public static Precondition CreatePrecondition(string condition = "value is not null")
        => new(condition, CreateFullTypeName("ArgumentNullException"), PreconditionDescription);

    public static Postcondition CreatePostcondition(string condition = "result >= 0")
        => new(condition, PostconditionDescription);

    public static MethodContract CreateMethodContract(string signature = MethodSignature)
        => new(signature, inheritDoc: null, [CreatePrecondition()], [CreatePostcondition()], [CreateFullTypeName()], noThrow: false);

    public static TypeContract CreateTypeContract(string signature = TypeSignature)
        => new(signature, [CreateMethodContract()]);

    public static NamespaceContract CreateNamespaceContract(string @namespace = Namespace)
        => new(@namespace, [CreateTypeContract()]);

    public static AssemblyContract CreateAssemblyContract(string name = AssemblyName)
        => new("0123456789ABCDEF", name, "10.0.0.0", [CreateNamespaceContract()]);
}
