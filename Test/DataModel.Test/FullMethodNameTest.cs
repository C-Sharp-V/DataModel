namespace CSharpV.Models.Test;

using System;
using NUnit.Framework;

[TestFixture]
internal class FullMethodNameTest
{
    [Test]
    public void TestMembers()
    {
        const string Namespace = "System.Collections.Generic";
        const string TypeName = "List`1";
        const string Signature = "Add(`0)";

        FullMethodName Instance = new(Namespace, TypeName, Signature);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Namespace, Is.EqualTo(Namespace));
        Assert.That(Instance.TypeName, Is.EqualTo(TypeName));
        Assert.That(Instance.Signature, Is.EqualTo(Signature));
    }

    [Test]
    public void TestNoValidation()
    {
        const string Signature = "not a valid signature";
        FullMethodName Instance = new(string.Empty, string.Empty, Signature);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Namespace, Is.Empty);
        Assert.That(Instance.TypeName, Is.Empty);
        Assert.That(Instance.Signature, Is.EqualTo(Signature));
    }

    [Test]
    public void TestEqual()
    {
        FullMethodName First = new("System", "String", "Clone");
        FullMethodName Second = new("System", "String", "Clone");

        Assert.That(First, Is.EqualTo(Second));
    }

    [Test]
    public void TestHashCode()
    {
        FullMethodName First = new("System", "String", "Clone");
        FullMethodName Second = new("System", "String", "Clone");

        Assert.That(First.GetHashCode(), Is.EqualTo(Second.GetHashCode()));
    }

    [Test]
    public void TestNotEqual()
    {
        FullMethodName Instance = new("System", "String", "Clone");
        FullMethodName OtherNamespace = new("System.Text", "String", "Clone");
        FullMethodName OtherTypeName = new("System", "Int32", "Clone");
        FullMethodName OtherSignature = new("System", "String", "#ctor");

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance, Is.Not.EqualTo(OtherNamespace));
        Assert.That(Instance, Is.Not.EqualTo(OtherTypeName));
        Assert.That(Instance, Is.Not.EqualTo(OtherSignature));
    }

    [Test]
    public void TestNotEqualToNullOrOtherType()
    {
        FullMethodName Instance = new("System", "String", "Clone");
        object OtherType = new FullTypeName("System", "String");
        // NUnit does not call Equals when one side is null, so the method is called directly.
        bool IsEqualToNull = Instance.Equals(Sample.CreateNull<FullMethodName>());

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance, Is.Not.EqualTo(OtherType));
        Assert.That(IsEqualToNull, Is.False);
    }

    [Test]
    public void TestCopy()
    {
        const string Namespace = "System";
        const string TypeName = "String";
        const string Signature = "Clone";
        const string OtherSignature = "#ctor";

        FullMethodName Instance = new(Namespace, TypeName, Signature);
        FullMethodName Copy = Instance with { Signature = OtherSignature };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Copy, Is.EqualTo(new FullMethodName(Namespace, TypeName, OtherSignature)));
        Assert.That(Instance.Signature, Is.EqualTo(Signature));
    }

    [Test]
    public void TestDeserialize()
    {
        const string Namespace = "System";
        const string TypeName = "Int32";
        const string Signature = "Parse(System.String)";
        const string Json = $$"""{"Namespace":"{{Namespace}}","TypeName":"{{TypeName}}","Signature":"{{Signature}}"}""";

        FullMethodName Instance = Sample.Deserialize<FullMethodName>(Json);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Namespace, Is.EqualTo(Namespace));
        Assert.That(Instance.TypeName, Is.EqualTo(TypeName));
        Assert.That(Instance.Signature, Is.EqualTo(Signature));
    }

    [Test]
    public void TestDeserializeMissing()
    {
        FullMethodName Instance = Sample.Deserialize<FullMethodName>("{}");

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Namespace, Is.Empty);
        Assert.That(Instance.TypeName, Is.Empty);
        Assert.That(Instance.Signature, Is.Empty);
    }

    [Test]
    public void TestDeserializeNull()
    {
        const string Null = "null";
        const string Json = $$"""{"Namespace":{{Null}},"TypeName":{{Null}},"Signature":{{Null}}}""";

        FullMethodName Instance = Sample.Deserialize<FullMethodName>(Json);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Namespace, Is.Empty);
        Assert.That(Instance.TypeName, Is.Empty);
        Assert.That(Instance.Signature, Is.Empty);
    }

    [Test]
    public void TestEmpty()
    {
        FullMethodName Instance = FullMethodName.Empty;

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Namespace, Is.Empty);
        Assert.That(Instance.TypeName, Is.Empty);
        Assert.That(Instance.Signature, Is.Empty);
        Assert.That(FullMethodName.Empty, Is.SameAs(Instance));
    }

    [Test]
    public void TestEmptyEqualsDeserializedEmptyObject()
    {
        FullMethodName Instance = Sample.Deserialize<FullMethodName>("{}");

        Assert.That(FullMethodName.Empty, Is.EqualTo(Instance));
    }
}
