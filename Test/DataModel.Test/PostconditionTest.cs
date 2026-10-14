namespace CSharpV.Models.Test;

using System;
using NUnit.Framework;

[TestFixture]
internal class PostconditionTest
{
    [Test]
    public void TestMembers()
    {
        const string Condition = "result >= 0";
        const string Description = "The result is not negative.";

        Postcondition Instance = new(Condition, Description);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Condition, Is.EqualTo(Condition));
        Assert.That(Instance.Description, Is.EqualTo(Description));
    }

    [Test]
    public void TestNoValidation()
    {
        Postcondition Instance = new(string.Empty, string.Empty);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Condition, Is.Empty);
        Assert.That(Instance.Description, Is.Empty);
    }

    [Test]
    public void TestEqual()
    {
        Postcondition First = Sample.CreatePostcondition();
        Postcondition Second = Sample.CreatePostcondition();

        Assert.That(First, Is.EqualTo(Second));
    }

    [Test]
    public void TestHashCode()
    {
        Postcondition First = Sample.CreatePostcondition();
        Postcondition Second = Sample.CreatePostcondition();

        Assert.That(First.GetHashCode(), Is.EqualTo(Second.GetHashCode()));
    }

    [Test]
    public void TestNotEqual()
    {
        Postcondition Instance = new("result >= 0", "The result is not negative.");
        Postcondition OtherCondition = new("result > 0", "The result is not negative.");
        Postcondition OtherDescription = new("result >= 0", string.Empty);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance, Is.Not.EqualTo(OtherCondition));
        Assert.That(Instance, Is.Not.EqualTo(OtherDescription));
    }

    [Test]
    public void TestNotEqualToNullOrOtherType()
    {
        Postcondition Instance = Sample.CreatePostcondition();
        object OtherType = Sample.CreatePrecondition();
        // NUnit does not call Equals when one side is null, so the method is called directly.
        bool IsEqualToNull = Instance.Equals(Sample.CreateNull<Postcondition>());

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance, Is.Not.EqualTo(OtherType));
        Assert.That(IsEqualToNull, Is.False);
    }

    [Test]
    public void TestCopy()
    {
        Postcondition Instance = Sample.CreatePostcondition();
        Postcondition Copy = Instance with { Description = string.Empty };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Copy.Condition, Is.EqualTo(Instance.Condition));
        Assert.That(Copy.Description, Is.Empty);
        Assert.That(Instance.Description, Is.EqualTo(Sample.PostconditionDescription));
    }

    [Test]
    public void TestDeserialize()
    {
        const string Condition = "result >= 0";
        const string Description = "The result is not negative.";
        const string Json = $$"""{"Condition":"{{Condition}}","Description":"{{Description}}"}""";

        Postcondition Instance = Sample.Deserialize<Postcondition>(Json);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Condition, Is.EqualTo(Condition));
        Assert.That(Instance.Description, Is.EqualTo(Description));
    }

    [Test]
    public void TestDeserializeMissing()
    {
        Postcondition Instance = Sample.Deserialize<Postcondition>("{}");

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Condition, Is.Empty);
        Assert.That(Instance.Description, Is.Empty);
    }

    [Test]
    public void TestDeserializeNull()
    {
        const string Null = "null";
        const string Json = $$"""{"Condition":{{Null}},"Description":{{Null}}}""";

        Postcondition Instance = Sample.Deserialize<Postcondition>(Json);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Condition, Is.Empty);
        Assert.That(Instance.Description, Is.Empty);
    }

    [Test]
    public void TestEmpty()
    {
        Postcondition Instance = Postcondition.Empty;

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Condition, Is.Empty);
        Assert.That(Instance.Description, Is.Empty);
        Assert.That(Postcondition.Empty, Is.SameAs(Instance));
    }

    [Test]
    public void TestEmptyEqualsDeserializedEmptyObject()
    {
        Postcondition Instance = Sample.Deserialize<Postcondition>("{}");

        Assert.That(Postcondition.Empty, Is.EqualTo(Instance));
    }
}
