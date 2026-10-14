namespace CSharpV.Models.Test;

using System;
using NUnit.Framework;

[TestFixture]
internal class PreconditionTest
{
    [Test]
    public void TestMembers()
    {
        const string Condition = "value is not null";
        const string Description = "The value is not null.";

        FullTypeName Exception = new("System", "ArgumentNullException");
        Precondition Instance = new(Condition, Exception, Description);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Condition, Is.EqualTo(Condition));
        Assert.That(Instance.Exception, Is.SameAs(Exception));
        Assert.That(Instance.Description, Is.EqualTo(Description));
    }

    [Test]
    public void TestNoValidation()
    {
        Precondition Instance = new(string.Empty, new FullTypeName(string.Empty, string.Empty), string.Empty);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Condition, Is.Empty);
        Assert.That(Instance.Description, Is.Empty);
    }

    [Test]
    public void TestEqual()
    {
        Precondition First = Sample.CreatePrecondition();
        Precondition Second = Sample.CreatePrecondition();

        Assert.That(First, Is.EqualTo(Second));
    }

    [Test]
    public void TestHashCode()
    {
        Precondition First = Sample.CreatePrecondition();
        Precondition Second = Sample.CreatePrecondition();

        Assert.That(First.GetHashCode(), Is.EqualTo(Second.GetHashCode()));
    }

    [Test]
    public void TestNotEqual()
    {
        FullTypeName Exception = new("System", "ArgumentNullException");
        Precondition Instance = new("value is not null", Exception, "The value is not null.");
        Precondition OtherCondition = new("value.Length > 0", Exception, "The value is not null.");
        Precondition OtherException = new("value is not null", new FullTypeName("System", "ArgumentException"), "The value is not null.");
        Precondition OtherDescription = new("value is not null", Exception, string.Empty);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance, Is.Not.EqualTo(OtherCondition));
        Assert.That(Instance, Is.Not.EqualTo(OtherException));
        Assert.That(Instance, Is.Not.EqualTo(OtherDescription));
    }

    [Test]
    public void TestNotEqualToNullOrOtherType()
    {
        Precondition Instance = Sample.CreatePrecondition();
        object OtherType = Sample.CreatePostcondition();
        // NUnit does not call Equals when one side is null, so the method is called directly.
        bool IsEqualToNull = Instance.Equals(Sample.CreateNull<Precondition>());

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance, Is.Not.EqualTo(OtherType));
        Assert.That(IsEqualToNull, Is.False);
    }

    [Test]
    public void TestCopy()
    {
        Precondition Instance = Sample.CreatePrecondition();
        Precondition Copy = Instance with { Description = string.Empty };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Copy.Condition, Is.EqualTo(Instance.Condition));
        Assert.That(Copy.Exception, Is.EqualTo(Instance.Exception));
        Assert.That(Copy.Description, Is.Empty);
        Assert.That(Instance.Description, Is.EqualTo(Sample.PreconditionDescription));
    }

    [Test]
    public void TestDeserialize()
    {
        const string Condition = "value is not null";
        const string Namespace = "System";
        const string TypeName = "ArgumentNullException";
        const string Description = "The value is not null.";
        const string Json = $$"""{"Condition":"{{Condition}}","Exception":{"Namespace":"{{Namespace}}","TypeName":"{{TypeName}}"},"Description":"{{Description}}"}""";

        Precondition Instance = Sample.Deserialize<Precondition>(Json);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Condition, Is.EqualTo(Condition));
        Assert.That(Instance.Exception, Is.EqualTo(new FullTypeName(Namespace, TypeName)));
        Assert.That(Instance.Description, Is.EqualTo(Description));
    }

    [Test]
    public void TestDeserializeMissing()
    {
        Precondition Instance = Sample.Deserialize<Precondition>("{}");

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Condition, Is.Empty);
        Assert.That(Instance.Exception, Is.EqualTo(new FullTypeName(string.Empty, string.Empty)));
        Assert.That(Instance.Description, Is.Empty);
    }

    [Test]
    public void TestDeserializeNull()
    {
        const string Null = "null";
        const string Json = $$"""{"Condition":{{Null}},"Exception":{{Null}},"Description":{{Null}}}""";

        Precondition Instance = Sample.Deserialize<Precondition>(Json);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Condition, Is.Empty);
        Assert.That(Instance.Exception, Is.EqualTo(new FullTypeName(string.Empty, string.Empty)));
        Assert.That(Instance.Description, Is.Empty);
    }

    [Test]
    public void TestEmpty()
    {
        Precondition Instance = Precondition.Empty;

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Condition, Is.Empty);
        Assert.That(Instance.Exception, Is.EqualTo(FullTypeName.Empty));
        Assert.That(Instance.Description, Is.Empty);
        Assert.That(Precondition.Empty, Is.SameAs(Instance));
    }

    [Test]
    public void TestEmptyEqualsDeserializedEmptyObject()
    {
        Precondition Instance = Sample.Deserialize<Precondition>("{}");

        Assert.That(Precondition.Empty, Is.EqualTo(Instance));
    }
}
