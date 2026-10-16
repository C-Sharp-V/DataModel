namespace CSharpV.Models.Test;

using System;
using System.Collections.Immutable;
using System.Text.Json;
using NUnit.Framework;

[TestFixture]
internal class MethodContractTest
{
    [Test]
    public void TestMembers()
    {
        const string Signature = "Parse(System.String)";
        Precondition Precondition = Sample.CreatePrecondition();
        Postcondition Postcondition = Sample.CreatePostcondition();
        FullTypeName Exception = Sample.CreateFullTypeName();
        MethodContract Instance = new(Signature, InheritDoc: null, [Precondition], [Postcondition], [Exception], NoThrow: false);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Signature, Is.EqualTo(Signature));
        Assert.That(Instance.InheritDoc, Is.Null);
        Assert.That(Instance.Preconditions, Has.Length.EqualTo(1));
        Assert.That(Instance.Preconditions[0], Is.SameAs(Precondition));
        Assert.That(Instance.Postconditions, Has.Length.EqualTo(1));
        Assert.That(Instance.Postconditions[0], Is.SameAs(Postcondition));
        Assert.That(Instance.Exceptions, Has.Length.EqualTo(1));
        Assert.That(Instance.Exceptions[0], Is.SameAs(Exception));
        Assert.That(Instance.NoThrow, Is.False);
    }

    [Test]
    public void TestInheritDoc()
    {
        FullMethodName InheritDoc = Sample.CreateFullMethodName();
        MethodContract Instance = new("Parse(System.String)", InheritDoc, [], [], [], NoThrow: false);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.InheritDoc, Is.SameAs(InheritDoc));
        Assert.That(Instance.Preconditions, Is.Empty);
        Assert.That(Instance.Postconditions, Is.Empty);
        Assert.That(Instance.Exceptions, Is.Empty);
    }

    [Test]
    public void TestUnnamedInheritDoc()
    {
        MethodContract Instance = new("Parse(System.String)", FullMethodName.Empty, [], [], [], NoThrow: false);
        MethodContract Named = Instance with { InheritDoc = Sample.CreateFullMethodName() };
        MethodContract NotInherited = Instance with { InheritDoc = null };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.InheritDoc, Is.SameAs(FullMethodName.Empty));
        Assert.That(Instance, Is.EqualTo(Instance with { InheritDoc = new FullMethodName(string.Empty, string.Empty, string.Empty) }));
        Assert.That(Instance, Is.Not.EqualTo(Named));
        Assert.That(Instance, Is.Not.EqualTo(NotInherited));
        Assert.That(NotInherited, Is.Not.EqualTo(Instance));
    }

    [Test]
    public void TestNoValidation()
    {
        FullMethodName InheritDoc = Sample.CreateFullMethodName();
        MethodContract NoThrowWithExceptions = new(string.Empty, InheritDoc: null, [], [], [Sample.CreateFullTypeName()], NoThrow: true);
        MethodContract InheritDocWithContent = new("Parse(System.String)", InheritDoc, [Sample.CreatePrecondition()], [Sample.CreatePostcondition()], [Sample.CreateFullTypeName()], NoThrow: true);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(NoThrowWithExceptions.Signature, Is.Empty);
        Assert.That(NoThrowWithExceptions.NoThrow, Is.True);
        Assert.That(NoThrowWithExceptions.Exceptions, Has.Length.EqualTo(1));
        Assert.That(InheritDocWithContent.InheritDoc, Is.SameAs(InheritDoc));
        Assert.That(InheritDocWithContent.NoThrow, Is.True);
        Assert.That(InheritDocWithContent.Preconditions, Has.Length.EqualTo(1));
        Assert.That(InheritDocWithContent.Postconditions, Has.Length.EqualTo(1));
        Assert.That(InheritDocWithContent.Exceptions, Has.Length.EqualTo(1));
    }

    [Test]
    public void TestDuplicates()
    {
        Precondition Precondition = Sample.CreatePrecondition();
        Postcondition Postcondition = Sample.CreatePostcondition();
        FullTypeName Exception = Sample.CreateFullTypeName();
        MethodContract Instance = new("Parse(System.String)", InheritDoc: null, [Precondition, Precondition], [Postcondition, Postcondition], [Exception, Exception], NoThrow: false);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Preconditions, Has.Length.EqualTo(2));
        Assert.That(Instance.Postconditions, Has.Length.EqualTo(2));
        Assert.That(Instance.Exceptions, Has.Length.EqualTo(2));
    }

    [Test]
    public void TestDefaultCollections()
    {
        MethodContract Instance = new("Parse(System.String)", InheritDoc: null, Preconditions: default, Postconditions: default, Exceptions: default, NoThrow: false);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Preconditions.IsDefault, Is.False);
        Assert.That(Instance.Preconditions, Is.Empty);
        Assert.That(Instance.Postconditions.IsDefault, Is.False);
        Assert.That(Instance.Postconditions, Is.Empty);
        Assert.That(Instance.Exceptions.IsDefault, Is.False);
        Assert.That(Instance.Exceptions, Is.Empty);
    }

    [Test]
    public void TestDefaultPreconditionsInCopy()
    {
        MethodContract Copy = Sample.CreateMethodContract() with { Preconditions = default };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Copy.Preconditions.IsDefault, Is.False);
        Assert.That(Copy.Preconditions, Is.Empty);
    }

    [Test]
    public void TestDefaultPostconditionsInCopy()
    {
        MethodContract Copy = Sample.CreateMethodContract() with { Postconditions = default };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Copy.Postconditions.IsDefault, Is.False);
        Assert.That(Copy.Postconditions, Is.Empty);
    }

    [Test]
    public void TestDefaultExceptionsInCopy()
    {
        MethodContract Copy = Sample.CreateMethodContract() with { Exceptions = default };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Copy.Exceptions.IsDefault, Is.False);
        Assert.That(Copy.Exceptions, Is.Empty);
    }

    [Test]
    public void TestCollectionsInCopy()
    {
        Precondition Precondition = Sample.CreatePrecondition("text.Length > 0");
        Postcondition Postcondition = Sample.CreatePostcondition("result < 10");
        FullTypeName Exception = Sample.CreateFullTypeName("FormatException");
        MethodContract Copy = Sample.CreateMethodContract() with { Preconditions = [Precondition], Postconditions = [Postcondition], Exceptions = [Exception] };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Copy.Preconditions, Has.Length.EqualTo(1));
        Assert.That(Copy.Preconditions[0], Is.SameAs(Precondition));
        Assert.That(Copy.Postconditions, Has.Length.EqualTo(1));
        Assert.That(Copy.Postconditions[0], Is.SameAs(Postcondition));
        Assert.That(Copy.Exceptions, Has.Length.EqualTo(1));
        Assert.That(Copy.Exceptions[0], Is.SameAs(Exception));
    }

    [Test]
    public void TestEqual()
    {
        MethodContract First = Sample.CreateMethodContract();
        MethodContract Second = Sample.CreateMethodContract();

        Assert.That(First, Is.EqualTo(Second));
    }

    [Test]
    public void TestEqualWithInheritDoc()
    {
        MethodContract First = new("Parse(System.String)", Sample.CreateFullMethodName(), [], [], [], NoThrow: false);
        MethodContract Second = new("Parse(System.String)", Sample.CreateFullMethodName(), [], [], [], NoThrow: false);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(First, Is.EqualTo(Second));
        Assert.That(First.GetHashCode(), Is.EqualTo(Second.GetHashCode()));
    }

    [Test]
    public void TestHashCode()
    {
        MethodContract First = Sample.CreateMethodContract();
        MethodContract Second = Sample.CreateMethodContract();

        Assert.That(First.GetHashCode(), Is.EqualTo(Second.GetHashCode()));
    }

    [Test]
    public void TestHashCodeOfDifferentPreconditions()
    {
        MethodContract Instance = Sample.CreateMethodContract() with { Preconditions = [Sample.CreatePrecondition("value is not null")] };
        MethodContract Other = Instance with { Preconditions = [Sample.CreatePrecondition("value.Length > 0")] };

        Assert.That(Instance.GetHashCode(), Is.Not.EqualTo(Other.GetHashCode()));
    }

    [Test]
    public void TestHashCodeOfDifferentPostconditions()
    {
        MethodContract Instance = Sample.CreateMethodContract() with { Postconditions = [Sample.CreatePostcondition("result >= 0")] };
        MethodContract Other = Instance with { Postconditions = [Sample.CreatePostcondition("result > 0")] };

        Assert.That(Instance.GetHashCode(), Is.Not.EqualTo(Other.GetHashCode()));
    }

    [Test]
    public void TestHashCodeOfDifferentExceptions()
    {
        MethodContract Instance = Sample.CreateMethodContract() with { Exceptions = [Sample.CreateFullTypeName("ArgumentException")] };
        MethodContract Other = Instance with { Exceptions = [Sample.CreateFullTypeName("FormatException")] };

        Assert.That(Instance.GetHashCode(), Is.Not.EqualTo(Other.GetHashCode()));
    }

    [Test]
    public void TestNotEqual()
    {
        MethodContract Instance = Sample.CreateMethodContract();
        MethodContract OtherSignature = Instance with { Signature = "#ctor" };
        MethodContract OtherInheritDoc = Instance with { InheritDoc = Sample.CreateFullMethodName() };
        MethodContract OtherNoThrow = Instance with { NoThrow = true };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance, Is.Not.EqualTo(OtherSignature));
        Assert.That(Instance, Is.Not.EqualTo(OtherInheritDoc));
        Assert.That(OtherInheritDoc, Is.Not.EqualTo(Instance));
        Assert.That(OtherInheritDoc, Is.Not.EqualTo(OtherInheritDoc with { InheritDoc = Sample.CreateFullMethodName("#ctor") }));
        Assert.That(Instance, Is.Not.EqualTo(OtherNoThrow));
    }

    [Test]
    public void TestNotEqualPreconditions()
    {
        Precondition First = Sample.CreatePrecondition("first is not null");
        Precondition Second = Sample.CreatePrecondition("second is not null");
        MethodContract Instance = CreateWithPreconditions([First, Second]);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance, Is.Not.EqualTo(CreateWithPreconditions([First, First])));
        Assert.That(Instance, Is.Not.EqualTo(CreateWithPreconditions([Second, First])));
        Assert.That(Instance, Is.Not.EqualTo(CreateWithPreconditions([First])));
        Assert.That(Instance, Is.Not.EqualTo(CreateWithPreconditions([])));
    }

    [Test]
    public void TestNotEqualPostconditions()
    {
        Postcondition First = Sample.CreatePostcondition("result >= 0");
        Postcondition Second = Sample.CreatePostcondition("result < 10");
        MethodContract Instance = CreateWithPostconditions([First, Second]);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance, Is.Not.EqualTo(CreateWithPostconditions([First, First])));
        Assert.That(Instance, Is.Not.EqualTo(CreateWithPostconditions([Second, First])));
        Assert.That(Instance, Is.Not.EqualTo(CreateWithPostconditions([First])));
        Assert.That(Instance, Is.Not.EqualTo(CreateWithPostconditions([])));
    }

    [Test]
    public void TestNotEqualExceptions()
    {
        FullTypeName First = Sample.CreateFullTypeName("ArgumentException");
        FullTypeName Second = Sample.CreateFullTypeName("FormatException");
        MethodContract Instance = CreateWithExceptions([First, Second]);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance, Is.Not.EqualTo(CreateWithExceptions([First, First])));
        Assert.That(Instance, Is.Not.EqualTo(CreateWithExceptions([Second, First])));
        Assert.That(Instance, Is.Not.EqualTo(CreateWithExceptions([First])));
        Assert.That(Instance, Is.Not.EqualTo(CreateWithExceptions([])));
    }

    [Test]
    public void TestNotEqualToNullOrOtherType()
    {
        MethodContract Instance = Sample.CreateMethodContract();
        object OtherType = Sample.CreateTypeContract();
        // NUnit does not call Equals when one side is null, so the method is called directly.
        bool IsEqualToNull = Instance.Equals(Sample.CreateNull<MethodContract>());

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance, Is.Not.EqualTo(OtherType));
        Assert.That(IsEqualToNull, Is.False);
    }

    [Test]
    public void TestCopy()
    {
        const string OtherSignature = "#ctor";
        MethodContract Instance = Sample.CreateMethodContract();
        MethodContract Copy = Instance with { Signature = OtherSignature };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Copy.Signature, Is.EqualTo(OtherSignature));
        Assert.That(Copy.Preconditions, Is.EqualTo(Instance.Preconditions));
        Assert.That(Copy.Postconditions, Is.EqualTo(Instance.Postconditions));
        Assert.That(Copy.Exceptions, Is.EqualTo(Instance.Exceptions));
        Assert.That(Instance.Signature, Is.EqualTo(Sample.MethodSignature));
    }

    private static MethodContract CreateWithPreconditions(ImmutableArray<Precondition> preconditions)
        => new("Parse(System.String)", InheritDoc: null, preconditions, [], [], NoThrow: false);

    private static MethodContract CreateWithPostconditions(ImmutableArray<Postcondition> postconditions)
        => new("Parse(System.String)", InheritDoc: null, [], postconditions, [], NoThrow: false);

    private static MethodContract CreateWithExceptions(ImmutableArray<FullTypeName> exceptions)
        => new("Parse(System.String)", InheritDoc: null, [], [], exceptions, NoThrow: false);

    [Test]
    public void TestDeserialize()
    {
        const string Signature = "ToString";
        const string Namespace = "System";
        const string TypeName = "Object";
        const string Json = $$"""
            {
                "Signature": "{{Signature}}",
                "InheritDoc": { "Namespace": "{{Namespace}}", "TypeName": "{{TypeName}}", "Signature": "{{Signature}}" },
                "Preconditions": [{}],
                "Postconditions": [{}, {}],
                "Exceptions": [{}, {}, {}],
                "NoThrow": true
            }
            """;

        MethodContract Instance = Sample.Deserialize<MethodContract>(Json);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Signature, Is.EqualTo(Signature));
        Assert.That(Instance.InheritDoc, Is.EqualTo(new FullMethodName(Namespace, TypeName, Signature)));
        Assert.That(Instance.Preconditions, Has.Length.EqualTo(1));
        Assert.That(Instance.Postconditions, Has.Length.EqualTo(2));
        Assert.That(Instance.Exceptions, Has.Length.EqualTo(3));
        Assert.That(Instance.NoThrow, Is.True);
    }

    [Test]
    public void TestDeserializeUnnamedInheritDoc()
    {
        const string EmptyObject = "{}";
        const string EmptyObjectJson = $$"""{"InheritDoc":{{EmptyObject}}}""";
        const string EmptyMembersJson = $$$"""{"InheritDoc":{"{{{nameof(FullMethodName.Namespace)}}}":"","{{{nameof(FullMethodName.TypeName)}}}":"","{{{nameof(FullMethodName.Signature)}}}":""}}""";

        MethodContract FromEmptyObject = Sample.Deserialize<MethodContract>(EmptyObjectJson);
        MethodContract FromEmptyMembers = Sample.Deserialize<MethodContract>(EmptyMembersJson);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(FromEmptyObject.InheritDoc, Is.EqualTo(FullMethodName.Empty));
        Assert.That(FromEmptyMembers.InheritDoc, Is.EqualTo(FullMethodName.Empty));
    }

    [Test]
    public void TestDeserializeMissing()
    {
        MethodContract Instance = Sample.Deserialize<MethodContract>("{}");

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Signature, Is.Empty);
        Assert.That(Instance.InheritDoc, Is.Null);
        Assert.That(Instance.Preconditions.IsDefault, Is.False);
        Assert.That(Instance.Preconditions, Is.Empty);
        Assert.That(Instance.Postconditions.IsDefault, Is.False);
        Assert.That(Instance.Postconditions, Is.Empty);
        Assert.That(Instance.Exceptions.IsDefault, Is.False);
        Assert.That(Instance.Exceptions, Is.Empty);
        Assert.That(Instance.NoThrow, Is.False);
    }

    [Test]
    public void TestDeserializeNull()
    {
        const string Null = "null";
        const string Json = $$"""{"Signature":{{Null}},"InheritDoc":{{Null}}}""";

        MethodContract Instance = Sample.Deserialize<MethodContract>(Json);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Signature, Is.Empty);
        Assert.That(Instance.InheritDoc, Is.Null);
        Assert.That(Instance.Preconditions.IsDefault, Is.False);
        Assert.That(Instance.Preconditions, Is.Empty);
        Assert.That(Instance.Postconditions.IsDefault, Is.False);
        Assert.That(Instance.Postconditions, Is.Empty);
        Assert.That(Instance.Exceptions.IsDefault, Is.False);
        Assert.That(Instance.Exceptions, Is.Empty);
    }

    [Test]
    public void TestDeserializeNullCollection()
    {
        const string Null = "null";
        const string NullPreconditions = $$"""{"Signature":"ToString","Preconditions":{{Null}}}""";
        const string NullPostconditions = $$"""{"Signature":"ToString","Postconditions":{{Null}}}""";
        const string NullExceptions = $$"""{"Signature":"ToString","Exceptions":{{Null}}}""";

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => Sample.Deserialize<MethodContract>(NullPreconditions), Throws.TypeOf<JsonException>());
        Assert.That(() => Sample.Deserialize<MethodContract>(NullPostconditions), Throws.TypeOf<JsonException>());
        Assert.That(() => Sample.Deserialize<MethodContract>(NullExceptions), Throws.TypeOf<JsonException>());
    }

    [Test]
    public void TestEmpty()
    {
        MethodContract Instance = MethodContract.Empty;

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Signature, Is.Empty);
        Assert.That(Instance.InheritDoc, Is.Null);
        Assert.That(Instance.Preconditions.IsDefault, Is.False);
        Assert.That(Instance.Preconditions, Is.Empty);
        Assert.That(Instance.Postconditions.IsDefault, Is.False);
        Assert.That(Instance.Postconditions, Is.Empty);
        Assert.That(Instance.Exceptions.IsDefault, Is.False);
        Assert.That(Instance.Exceptions, Is.Empty);
        Assert.That(Instance.NoThrow, Is.False);
        Assert.That(MethodContract.Empty, Is.SameAs(Instance));
    }

    [Test]
    public void TestEmptyEqualsDeserializedEmptyObject()
    {
        MethodContract Instance = Sample.Deserialize<MethodContract>("{}");

        Assert.That(MethodContract.Empty, Is.EqualTo(Instance));
    }
}
