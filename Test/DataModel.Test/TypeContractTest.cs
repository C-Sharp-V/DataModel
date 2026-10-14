namespace CSharpV.Models.Test;

using System;
using System.Text.Json;
using NUnit.Framework;

[TestFixture]
internal class TypeContractTest
{
    [Test]
    public void TestMembers()
    {
        const string Signature = "System.Collections.Generic.List`1";
        MethodContract Method = Sample.CreateMethodContract();
        TypeContract Instance = new(Signature, [Method]);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Signature, Is.EqualTo(Signature));
        Assert.That(Instance.Methods, Has.Length.EqualTo(1));
        Assert.That(Instance.Methods[0], Is.SameAs(Method));
    }

    [Test]
    public void TestNoValidation()
    {
        TypeContract Instance = new(string.Empty, []);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Signature, Is.Empty);
        Assert.That(Instance.Methods, Is.Empty);
    }

    [Test]
    public void TestDuplicates()
    {
        MethodContract Method = Sample.CreateMethodContract();
        TypeContract Instance = new("System.Int32", [Method, Method]);

        Assert.That(Instance.Methods, Has.Length.EqualTo(2));
    }

    [Test]
    public void TestDefaultCollection()
    {
        TypeContract Instance = new("System.Int32", Methods: default);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Methods.IsDefault, Is.False);
        Assert.That(Instance.Methods, Is.Empty);
    }

    [Test]
    public void TestDefaultCollectionInCopy()
    {
        TypeContract Copy = Sample.CreateTypeContract() with { Methods = default };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Copy.Methods.IsDefault, Is.False);
        Assert.That(Copy.Methods, Is.Empty);
    }

    [Test]
    public void TestCollectionInCopy()
    {
        MethodContract Method = Sample.CreateMethodContract("ToString");
        TypeContract Copy = Sample.CreateTypeContract() with { Methods = [Method] };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Copy.Methods, Has.Length.EqualTo(1));
        Assert.That(Copy.Methods[0], Is.SameAs(Method));
    }

    [Test]
    public void TestEqual()
    {
        TypeContract First = Sample.CreateTypeContract();
        TypeContract Second = Sample.CreateTypeContract();

        Assert.That(First, Is.EqualTo(Second));
    }

    [Test]
    public void TestEqualEmpty()
    {
        TypeContract First = new("System.Int32", []);
        TypeContract Second = new("System.Int32", []);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(First, Is.EqualTo(Second));
        Assert.That(First.GetHashCode(), Is.EqualTo(Second.GetHashCode()));
    }

    [Test]
    public void TestHashCode()
    {
        TypeContract First = Sample.CreateTypeContract();
        TypeContract Second = Sample.CreateTypeContract();

        Assert.That(First.GetHashCode(), Is.EqualTo(Second.GetHashCode()));
    }

    [Test]
    public void TestHashCodeOfDifferentItems()
    {
        TypeContract Instance = Sample.CreateTypeContract() with { Methods = [Sample.CreateMethodContract("Parse(System.String)")] };
        TypeContract Other = Instance with { Methods = [Sample.CreateMethodContract("ToString")] };

        Assert.That(Instance.GetHashCode(), Is.Not.EqualTo(Other.GetHashCode()));
    }

    [Test]
    public void TestNotEqual()
    {
        MethodContract First = Sample.CreateMethodContract("Parse(System.String)");
        MethodContract Second = Sample.CreateMethodContract("ToString");
        TypeContract Instance = new("System.Int32", [First, Second]);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance, Is.Not.EqualTo(new TypeContract("System.Int64", [First, Second])));
        Assert.That(Instance, Is.Not.EqualTo(new TypeContract("System.Int32", [First, First])));
        Assert.That(Instance, Is.Not.EqualTo(new TypeContract("System.Int32", [Second, First])));
        Assert.That(Instance, Is.Not.EqualTo(new TypeContract("System.Int32", [First])));
        Assert.That(Instance, Is.Not.EqualTo(new TypeContract("System.Int32", [])));
    }

    [Test]
    public void TestNotEqualToNullOrOtherType()
    {
        TypeContract Instance = Sample.CreateTypeContract();
        object OtherType = Sample.CreateNamespaceContract();
        // NUnit does not call Equals when one side is null, so the method is called directly.
        bool IsEqualToNull = Instance.Equals(Sample.CreateNull<TypeContract>());

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance, Is.Not.EqualTo(OtherType));
        Assert.That(IsEqualToNull, Is.False);
    }

    [Test]
    public void TestCopy()
    {
        const string OtherSignature = "System.Int64";
        TypeContract Instance = Sample.CreateTypeContract();
        TypeContract Copy = Instance with { Signature = OtherSignature };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Copy.Signature, Is.EqualTo(OtherSignature));
        Assert.That(Copy.Methods, Is.EqualTo(Instance.Methods));
        Assert.That(Instance.Signature, Is.EqualTo(Sample.TypeSignature));
    }

    [Test]
    public void TestDeserialize()
    {
        const string Signature = "System.Collections.Generic.List`1";
        const string Json = $$"""{"Signature":"{{Signature}}","Methods":[{},{}]}""";

        TypeContract Instance = Sample.Deserialize<TypeContract>(Json);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Signature, Is.EqualTo(Signature));
        Assert.That(Instance.Methods, Has.Length.EqualTo(2));
    }

    [Test]
    public void TestDeserializeMissing()
    {
        TypeContract Instance = Sample.Deserialize<TypeContract>("{}");

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Signature, Is.Empty);
        Assert.That(Instance.Methods.IsDefault, Is.False);
        Assert.That(Instance.Methods, Is.Empty);
    }

    [Test]
    public void TestDeserializeNull()
    {
        const string Null = "null";
        const string Json = $$"""{"Signature":{{Null}}}""";

        TypeContract Instance = Sample.Deserialize<TypeContract>(Json);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Signature, Is.Empty);
        Assert.That(Instance.Methods.IsDefault, Is.False);
        Assert.That(Instance.Methods, Is.Empty);
    }

    [Test]
    public void TestDeserializeNullCollection()
    {
        const string Null = "null";
        const string Json = $$"""{"Signature":"System.Int32","Methods":{{Null}}}""";

        Assert.That(() => Sample.Deserialize<TypeContract>(Json), Throws.TypeOf<JsonException>());
    }

    [Test]
    public void TestEmpty()
    {
        TypeContract Instance = TypeContract.Empty;

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Signature, Is.Empty);
        Assert.That(Instance.Methods.IsDefault, Is.False);
        Assert.That(Instance.Methods, Is.Empty);
        Assert.That(TypeContract.Empty, Is.SameAs(Instance));
    }

    [Test]
    public void TestEmptyEqualsDeserializedEmptyObject()
    {
        TypeContract Instance = Sample.Deserialize<TypeContract>("{}");

        Assert.That(TypeContract.Empty, Is.EqualTo(Instance));
    }
}
