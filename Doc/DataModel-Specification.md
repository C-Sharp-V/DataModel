# Data Model - Specification

This is the specification document for the data model used in C#V components.

## Summary

This section is informative only and provides context.

C#V components (a documentation parser tool, an analyzer, a compiler, and more) share data and represent it internally as classes. To ensure that all components use the same data format, they import these classes from a shared assembly, which is specified here.

## Architecture

The data model is a .NET assembly, `CSharpV.DataModel`, targeting .NET 10 and .NET Standard 2.0. The .NET Standard 2.0 target allows the assembly to be loaded by components that cannot reference a .NET 10 assembly, such as a Roslyn analyzer or source generator. Both targets expose the same public classes, enums and members, and behave as specified in this document.

The assembly contains a set of public classes representing data. Unless specified otherwise, all instances of these classes are immutable:
+ They are `record` types with a custom implementation of `Equals` that uses `SequenceEqual` to compare collections. The definition of how items are ordered in these collections is outside the scope of this document. Duplicates (items that are equal according to `Equals`) are allowed, and whether that makes the collection valid or invalid is decided case by case, which is outside the scope of this document.
+ A custom implementation of `GetHashCode` is also defined to match the implementation of `Equals`.
+ Collections use either `ImmutableArray<T>` or `ImmutableList<T>`, depending on implementation considerations such as performance. When `ImmutableArray<T>` is used, the collection is either `ImmutableArray<T>.Empty` or not empty, but never the `default` value for that type.

The assembly also contains public enums, used as the type of some members of these classes.

Unless specified otherwise, all reference types, including `String`, are non-nullable.

All classes and enums are grouped in the `CSharpV.Models` namespace.

If a member is of type `String` and expected to contain a value in a specific format (a qualified name, for instance), the data model does not attempt to validate the string when it is populated. Instead, any code reading the member must validate its content before using it. A set of extensions, described in [this specification][data-model-extensions-spec], is provided for this purpose.

The same applies when different strings are expected to hold the same value (the same namespace, for instance): the data model does not check that they are consistent.

### JSON Serialization and Deserialization

An instance of any class of the data model can be obtained by deserializing a file in JSON format with the `System.Text.Json` deserializer.

The assembly also provides a public source-generated `JsonSerializerContext`, named `DataModelJsonContext` and placed in the `CSharpV.Models` namespace, that covers every class of the data model. Code that cannot use reflection-based serialization or deserialization, for instance because it is published with Native AOT, can use this context instead of declaring its own.

When a member requires a custom converter, the data model declares it itself with an attribute on the type of the member, so that code using the data model needs no custom converter. The rules of this section apply in the same way whether serialization and deserialization use reflection, with any options, or this context.

Serializing an instance of a class of the data model, with or without this context, produces JSON in the format described below, and deserializing that JSON produces an instance equal to the original one.

In the JSON file, an object represents an instance of a class and has one property per member of that class, with the name of the member. Static members, such as the `Empty` instances described below, are not represented. A collection is represented by a JSON array.

An enum member is represented by a JSON string, the name of its value, such as `"Declared"`. Deserialization also accepts the name in a different case, or the numeric value, as a JSON number or a JSON string. Any other string is invalid: deserialization fails and no instance is returned.

The code that implements the data model must allow this deserialization. In particular, when the property for a member is missing from the JSON file, deserialization succeeds and the member is initialized according to its type:
+ A `String` member is initialized with the empty string.
+ A collection member is initialized with an empty collection.
+ A `Boolean` member is initialized with `false`.
+ An enum member is initialized with the value whose number is 0.
+ A member that can be null is initialized with `null`.
+ A member whose type is a class of the data model, and that cannot be null, is initialized with an instance of that class whose members are themselves initialized according to these rules.

A property that is present with the value `null` is handled as if it were missing, unless the member is a collection. For a collection member, the value `null` is invalid: deserialization fails and no instance is returned.

As a result, an instance obtained from deserialization offers the same guarantees as an instance created in code: a member of a non-nullable reference type is never `null`, and a collection of type `ImmutableArray<T>` is never the `default` value for that type.

An instance obtained from deserialization can be invalid because of its content: a string that is empty or does not follow the expected format, strings that are not consistent with each other, an enum member whose number is not that of a value of the enum, or a combination of members described as invalid in this document. These are the same cases as for an instance created with a constructor, and they are handled the same way: the data model does not check them.

### Empty Instances

Every class of the data model has a public static read-only property named `Empty`, of the type of that class, that always returns the same instance. Code can use it instead of `null` when it needs an instance of the class but has no data for it.

The members of an `Empty` instance are initialized according to the rules used for a property missing from a JSON file, described in the previous section:
+ A `String` member is the empty string.
+ A collection member is an empty collection.
+ A `Boolean` member is `false`.
+ An enum member is the value whose number is 0.
+ A member that can be null is `null`.
+ A member whose type is a class of the data model, and that cannot be null, is equal to the `Empty` instance of that class.

As a result, an `Empty` instance is equal to the instance obtained by deserializing an empty JSON object into the same class.

Because empty strings are invalid in most members, `Empty` instances are invalid, with three exceptions: `AssemblyContract.Empty`, whose members can all be empty, `MemberContract.Empty`, which has no string member, and `FullMemberName.Empty` when it is the value of the `InheritDoc` member of a `MethodContract` or `PropertyContract` object (see the [Method Contract Description](#method-contract-description) and [Property Contract Description](#property-contract-description) sections). The data model does not check this, in the same way as for any other instance.

## Limitations

This specification does not cover every C# construct. Any construct that this data model cannot represent must be considered unsupported by the entire framework that uses it. How this is handled is outside the scope of this document.

In particular, this data model covers classes, structs, records and interfaces, including nested ones, but only their invariants, methods and properties, not their events. It covers ordinary methods, constructors, static constructors, finalizers, operators including conversion operators, and explicit implementations of interface methods. It also covers properties, indexers, and explicit implementations of interface properties and indexers; their accessors are represented as part of the property, not as methods. Event accessors are not covered. Method and indexer parameters can be arrays, pointers, and parameters passed by reference (see the [Method Signature](#method-signature) and [Property Signature](#property-signature) sections), but parameters whose type is or contains a function pointer, such as `delegate*<int, void>` or `delegate*<void>[]`, are unsupported.

Operators and finalizers are represented by the names that the C# compiler gives them, such as `op_Addition` or `Finalize`. The data model does not tell them apart from ordinary methods with the same name.

Types declared in the global namespace are not supported, and no future version of this data model will support them. This includes any string that refers to such a type, such as the type of a method parameter or the name of an implemented interface.

In the rest of this document, a *declaring type* is a class, struct, record or interface.

### Full Names

This data model assumes that a namespace and a type name together identify a type uniquely across all assemblies. C# uses extern aliases to tell apart types that share a full name; this data model does not support them.

## Data Format Descriptions

### Versioning

This is the specification of version 7.0 of the data model. Future versions must update the version number as follows:
+ If classes or enums are added, static members are added to existing classes, or string formats are changed in a non-breaking way, only the minor version number is incremented. Static members are not part of the JSON format, so adding them does not change how data is exchanged.
+ If existing classes are otherwise modified or removed, the major version number is incremented and the minor version number is reset to zero. Changes to comments do not count. Breaking changes to string formats count as a modification of a class.

Version 1.1 adds the `Empty` static instances described in the [Empty Instances](#empty-instances) section.

Version 1.2 extends the method signature format to support arrays, pointers and parameters passed by reference, as described in the [Method Signature](#method-signature) section. Every method signature that is valid in version 1.1 is still valid, and represents the same method.

Version 2.0 adds the `ConditionSource` enum and the `Source` member of the `Precondition` and `Postcondition` classes, described in the [Condition Source Description](#condition-source-description) section. It also extends the string formats to support nested types, conversion operators, static constructors and explicit implementations of interface methods. Every string that is valid in version 1.2 is still valid, and represents the same namespace, type or method.

Version 3.0 adds support for properties and indexers:
+ The `MemberContract` class is added, described in the [Member Contract Description](#member-contract-description) section. The `Preconditions`, `Postconditions`, `Exceptions` and `NoThrow` members of the `MethodContract` class are moved to this class, and replaced by the `Contract` member of `MethodContract`.
+ The `PropertyContract` class is added, described in the [Property Contract Description](#property-contract-description) section, and the `Properties` member is added to the `TypeContract` class.
+ The `FullMethodName` class is renamed `FullMemberName`, described in the [Full Member Name Description](#full-member-name-description) section. Its members are unchanged.
+ The property signature format is added, described in the [Property Signature](#property-signature) section, and explicit implementation names can name a property or an indexer.

Note: `System.Text.Json` ignores JSON properties that do not match a member by default. As a result, deserializing a `MethodContract` object written in version 2.0 succeeds, but its preconditions, postconditions, exceptions and `NoThrow` value are lost: its `Contract` member is equal to `MemberContract.Empty`.

Version 4.0 adds support for type invariants:
+ The `Invariant` class is added, described in the [Invariant Description](#invariant-description) section.
+ The `Invariants` member is added to the `TypeContract` class.

Note: deserializing a `TypeContract` object written in version 3.0 succeeds, and its `Invariants` member is an empty collection. A component that uses version 3.0 ignores the `Invariants` property of a `TypeContract` object written in version 4.0, so the invariants are lost.

Version 5.0 separates the JSON serialization code from the classes of the data model:
+ The classes and enums move to the new `CSharpV.DataModel.Models` assembly, described in the [Architecture](#architecture) section. `DataModelJsonContext` stays in `CSharpV.DataModel`. Namespaces and members are unchanged.
+ The `ConditionSource` enum no longer names its converter with an attribute. The context declares it instead, so that reflection-based serialization and deserialization follow the rules of the [JSON Serialization and Deserialization](#json-serialization-and-deserialization) section only with the options of the context.

Note: the JSON format is unchanged, and data written with version 4.0 is read the same way with the context.

Version 6.0 moves the classes and enums back to the `CSharpV.DataModel` assembly, next to `DataModelJsonContext`, and removes the `CSharpV.DataModel.Models` assembly. Namespaces and members are unchanged. The `ConditionSource` enum names its converter with an attribute again, and the context no longer declares it, so that reflection-based serialization and deserialization follow the rules of the [JSON Serialization and Deserialization](#json-serialization-and-deserialization) section with any options, as in version 4.0.

Note: the JSON format is unchanged, and data written with version 5.0 is read the same way.

Version 7.0 supports a member that inherits its documentation and adds to it, for example an override that documents the exceptions it throws:
+ The `ThrowBehavior` enum is added, described in the [Throw Behavior Description](#throw-behavior-description) section.
+ The `NoThrow` member of the `MemberContract` class is replaced by the `ThrowBehavior` member. `NoThrow` set to `true` becomes `ThrowBehavior.NoThrow`, and `false` becomes `ThrowBehavior.Unspecified` or `ThrowBehavior.MayThrow`.
+ A `MethodContract` or `PropertyContract` object whose `InheritDoc` member is not `null` can have a non-empty contract, which completes the inherited contract, as described in the [Inherited Contracts](#inherited-contracts) section. In version 6.0, such a contract was always empty.

Note: deserializing a `MemberContract` object written in version 6.0 succeeds, but its `NoThrow` value is lost: its `ThrowBehavior` member is `ThrowBehavior.Unspecified`. A component that uses version 6.0 ignores the `ThrowBehavior` property of a `MemberContract` object written in version 7.0, so its `NoThrow` member is `false`.

It is up to assemblies using the data model to store the version they used along with data, and to specify which version is used during data exchange.

### Full Type Name Description

Class name: `FullTypeName`.

| Member Name | Type | Comment |
| ----------- | ---- | ------- |
| `Namespace` | `String` | The namespace qualified name. See the [Namespace Qualified Name](#namespace-qualified-name) section. |
| `TypeName` | `String` | The type name. See the [Type Name](#type-name) section. |

### Full Member Name Description

Class name: `FullMemberName`.

| Member Name | Type | Comment |
| ----------- | ---- | ------- |
| `Namespace` | `String` | The namespace qualified name. See the [Namespace Qualified Name](#namespace-qualified-name) section. |
| `TypeName` | `String` | The type name. See the [Type Name](#type-name) section. |
| `Signature` | `String` | The member signature: either a method signature, including its name and parameter types, or a property signature, including its name and, for an indexer, its parameter types. See the [Method Signature](#method-signature) and [Property Signature](#property-signature) sections. |

Note: a `FullMemberName` object does not state whether it names a method or a property. C# does not allow a method and a property, including an indexer, to have the same name in the same type, so the signature identifies the member without this information.

### Condition Source Description

Enum name: `ConditionSource`.

| Value | Number | Comment |
| ----- | ------ | ------- |
| `Manual` | 0 | The condition was written by hand, rather than obtained from the documentation of the method, property or type. |
| `Declared` | 1 | The condition was converted from documentation in which the author states it explicitly, such as a dedicated documentation tag. |
| `Inferred` | 2 | The condition was inferred from documentation that does not state it explicitly, such as the description of an exception the method or accessor throws. |

Note: how sources of conditions are found in documentation, and how code that uses the data model treats conditions according to their source, are outside the scope of this document.

### Throw Behavior Description

Enum name: `ThrowBehavior`.

| Value | Number | Comment |
| ----- | ------ | ------- |
| `Unspecified` | 0 | The contract does not state whether the method or accessor throws exceptions other than those associated with preconditions. If the method or property inherits its documentation, the behavior of the inherited contract applies. Otherwise, the method or accessor may throw other exceptions. |
| `NoThrow` | 1 | The method or accessor is known not to throw exceptions other than those associated with preconditions. |
| `MayThrow` | 2 | The method or accessor is stated to throw, or may throw, exceptions other than those associated with preconditions. |

Note: for a method or a property that does not inherit its documentation, `Unspecified` and `MayThrow` have the same meaning. They differ only for one that inherits its documentation, as described in the [Inherited Contracts](#inherited-contracts) section.

### Precondition Description

Class name: `Precondition`.

| Member Name | Type | Comment |
| ----------- | ---- | ------- |
| `Condition` | `String` | The string representation of the C# boolean expression that must be true for a call to the method or accessor to be valid. |
| `Exception` | `FullTypeName`  | The full type name of the exception the method or accessor throws if the condition is not met. |
| `Description` | `String`  | A user-friendly description of the precondition in plain text. It can be the empty string. |
| `Source` | `ConditionSource` | Where the precondition comes from. See the [Condition Source Description](#condition-source-description) section. |

Note: `Condition` is validated by a C# compiler; that validation is outside the scope of this document. The empty string, though, is invalid.

### Postcondition Description

Class name: `Postcondition`.

| Member Name | Type | Comment |
| ----------- | ---- | ------- |
| `Condition` | `String` | The string representation of the C# boolean expression that is true when the method or accessor returns. |
| `Description` | `String`  | A user-friendly description of the postcondition in plain text. It can be the empty string. |
| `Source` | `ConditionSource` | Where the postcondition comes from. See the [Condition Source Description](#condition-source-description) section. |

Note: `Condition` is validated by a C# compiler; that validation, or how the expression refers to the returned value, is outside the scope of this document. The empty string, though, is invalid.

Note: a `Postcondition` object whose `Source` is `ConditionSource.Inferred` is valid, but does not occur in practice.

### Invariant Description

Class name: `Invariant`.

| Member Name | Type | Comment |
| ----------- | ---- | ------- |
| `Condition` | `String` | The string representation of the C# boolean expression that is true for an instance of the declaring type after any of its constructors returns, and before and after each call to one of its public methods or accessors. |
| `Description` | `String`  | A user-friendly description of the invariant in plain text. It can be the empty string. |
| `Source` | `ConditionSource` | Where the invariant comes from. See the [Condition Source Description](#condition-source-description) section. |

Note: `Condition` is validated by a C# compiler; that validation is outside the scope of this document. The empty string, though, is invalid.

### Member Contract Description

Class name: `MemberContract`.

A `MemberContract` object is the contract of a method, or of one accessor of a property.

| Member Name | Type | Comment |
| ----------- | ---- | ------- |
| `Preconditions` | Collection of `Precondition` items | The list of the method or accessor preconditions. It can be empty. |
| `Postconditions` | Collection of `Postcondition` items | The list of the method or accessor postconditions. It can be empty. |
| `Exceptions` | Collection of `FullTypeName` items | The list of exceptions the method or accessor can throw, other than through its preconditions. It can contain exceptions that are also listed in `Preconditions`. It can be empty, and it is not necessarily exhaustive. |
| `ThrowBehavior` | `ThrowBehavior` | Whether the method or accessor can throw exceptions other than those associated with preconditions. See the [Throw Behavior Description](#throw-behavior-description) section. |

Note: If `ThrowBehavior` is `ThrowBehavior.NoThrow` and `Exceptions` is not empty, the `MemberContract` object is invalid, but the data model does not check this. Otherwise, the list of exceptions in the `Exceptions` member may be incomplete (the method or accessor could throw other exceptions).

### Method Contract Description

Class name: `MethodContract`.

| Member Name | Type | Comment |
| ----------- | ---- | ------- |
| `Signature` | `String` | The method signature, including its name and parameter types. See the [Method Signature](#method-signature) section. |
| `InheritDoc` | `FullMemberName` | **This member can be null**. The full name of the member whose documentation is inherited. If `null`, nothing is inherited. If `FullMemberName.Empty`, the documentation is inherited from a member that is not named (see below). |
| `Contract` | `MemberContract` | The method contract. See the [Member Contract Description](#member-contract-description) section. |

Note: If `InheritDoc` is not `null`, `Contract` completes the inherited contract, as described in the [Inherited Contracts](#inherited-contracts) section. It is equal to `MemberContract.Empty` if the method adds nothing to it.

Note: Because full type names are assumed to be unique across assemblies, the `FullMemberName` object is sufficient to uniquely specify a member.

Note: `InheritDoc` can be `FullMemberName.Empty`, which is equal to a `FullMemberName` object whose `Namespace`, `TypeName` and `Signature` members are all the empty string. This value means that the documentation is inherited, but the member it is inherited from is not named, as with an empty `<inheritdoc/>` element in C# documentation comments. In JSON, it is represented by an object with these three members set to the empty string, or by an empty object. Code that uses the data model must find the inherited member itself, for example in the base class or in an implemented interface. Any other `FullMemberName` object with an empty member is invalid as a value of `InheritDoc`, and the data model does not check this.

Note: How `InheritDoc` is resolved, and what happens in special cases such as an inheritance cycle or a member that is not named, are outside the scope of this document.

### Property Contract Description

Class name: `PropertyContract`.

In this section, "property" includes indexers.

| Member Name | Type | Comment |
| ----------- | ---- | ------- |
| `Signature` | `String` | The property signature, including its name and, for an indexer, its parameter types. See the [Property Signature](#property-signature) section. |
| `InheritDoc` | `FullMemberName` | **This member can be null**. The full name of the member whose documentation is inherited. If `null`, nothing is inherited. If `FullMemberName.Empty`, the documentation is inherited from a member that is not named (see below). |
| `GetterContract` | `MemberContract` | **This member can be null**. The contract of the `get` accessor. If `null`, there is no contract for the `get` accessor, whether the property has one or not. See the [Member Contract Description](#member-contract-description) section. |
| `SetterContract` | `MemberContract` | **This member can be null**. The contract of the `set` or `init` accessor. If `null`, there is no contract for the `set` or `init` accessor, whether the property has one or not. See the [Member Contract Description](#member-contract-description) section. |

Note: `GetterContract` and `SetterContract` do not state which accessors the property has. A documentation file does not give this information, so a contract obtained from one may have a contract for an accessor that the property does not have, such as a `SetterContract` for a property with only a `get` accessor. Such a contract is valid, and is never used, since code that uses the data model only looks for the contract of an accessor that exists.

Note: A property contract has at least one accessor contract. If both `GetterContract` and `SetterContract` are `null`, the `PropertyContract` object is invalid, but the data model does not check this.

Note: Whether the property has a `set` or an `init` accessor is not represented.

Note: If `InheritDoc` is not `null`, each of `GetterContract` and `SetterContract` that is not `null` completes the contract of the same accessor in the inherited contract, as described in the [Inherited Contracts](#inherited-contracts) section. It is equal to `MemberContract.Empty` if the property adds nothing to it.

Note: `InheritDoc` can be `FullMemberName.Empty`, with the same meaning and the same JSON representation as for the `InheritDoc` member of a `MethodContract` object (see the [Method Contract Description](#method-contract-description) section). Any other `FullMemberName` object with an empty member is invalid as a value of `InheritDoc`, and the data model does not check this.

Note: How `InheritDoc` is resolved, and what happens in special cases such as an inheritance cycle or a member that is not named, are outside the scope of this document.

### Inherited Contracts

A method or a property whose `InheritDoc` member is not `null` inherits the contract of another member, the *inherited member*, and its own contract completes it. Its *effective contract* is obtained from the effective contract of the inherited member, called the *inherited contract*, and from its own contract, called the *local contract*. For a property, this applies to each accessor separately: the inherited contract of the `get` accessor is the effective contract of the `get` accessor of the inherited member, and the local contract is the `GetterContract` of the property, and the same applies to the `set` or `init` accessor with `SetterContract`.

The effective contract is the `MemberContract` object whose members are:
+ `Preconditions`: the preconditions of the local contract if it has at least one, and the preconditions of the inherited contract otherwise.
+ `Postconditions`: the postconditions of the inherited contract, followed by those of the local contract.
+ `Exceptions`: the exceptions of the local contract if its `ThrowBehavior` member is `ThrowBehavior.NoThrow`, and the exceptions of the inherited contract, followed by those of the local contract, otherwise.
+ `ThrowBehavior`: the `ThrowBehavior` of the local contract if it is not `ThrowBehavior.Unspecified`, and the `ThrowBehavior` of the inherited contract otherwise.

A missing local contract, such as a `null` accessor contract, is handled as `MemberContract.Empty`. A missing inherited contract, such as an inherited member that has no contract, is handled as `MemberContract.Empty` as well. As a result, a member whose local contract is `MemberContract.Empty` has the inherited contract as its effective contract.

The effective contract of a member whose `InheritDoc` member is `null` is its own contract, and `ThrowBehavior.Unspecified` then has the same meaning as `ThrowBehavior.MayThrow`.

Note: the effective contract is calculated by code that uses the data model. This section states the rules of the calculation, and the data model does not enforce them.

Note: the effective contract is invalid if its `ThrowBehavior` member is `ThrowBehavior.NoThrow` and its `Exceptions` member is not empty, as described in the [Member Contract Description](#member-contract-description) section. With valid inherited and local contracts, this happens only when the inherited contract is `ThrowBehavior.NoThrow` and the local contract has exceptions but a `ThrowBehavior` member equal to `ThrowBehavior.Unspecified`. Such a combination of an inherited and a local contract is invalid, but the data model does not check this.

Note: a local contract whose `ThrowBehavior` member is `ThrowBehavior.NoThrow` removes the inherited exceptions, since a member can throw fewer exceptions than the inherited member, as it can make the postconditions stronger. For example, an override of a method whose documentation lists `IOException`, and that never performs I/O, can inherit the documentation and state that it does not throw. Its effective contract has no exceptions, and is valid. The local contract itself has no exceptions, otherwise it is invalid.

Note: the conditions of each contract refer to the parameters with the names of the member that states them. A member can give its parameters names that differ from those of the inherited member, such as an override that renames a parameter. Code that combines the contracts must match parameters by position, not by name.

Note: preconditions are replaced rather than combined, so that a member can relax the preconditions of the inherited member, as an override is allowed to. A member that keeps some inherited preconditions and changes others states all of them in its local contract, and a member that changes none states none, which is the common case. Postconditions are combined, since a member can only make them stronger.

Note: in principle, a member should not make the preconditions stricter than those of the inherited member. A client that calls the inherited member, such as an abstract method, only knows its contract: if that contract has no precondition that rejects a `null` argument, the client can pass `null`, and every implementation must accept it, either by handling it or by throwing an exception that is not the exception of a precondition. A precondition that every implementation needs must be stated on the inherited member itself, for example with an `<exception cref="ArgumentNullException">` tag in the documentation of the abstract method. In practice, many abstract and interface members don't document it, and their implementations state the precondition in their own documentation instead, as in `JsonConverter<T>.Read`. The data model represents such a contract as it is documented: the local preconditions replace the inherited ones, and the effective contract is that of the member actually called, without checking that it is consistent with the inherited one.

Note: a local contract without preconditions cannot state that the member has none, since the inherited preconditions then apply. A member that removes all of them states a single precondition that always holds, such as one whose `Condition` member is `true`. In documentation comments, this is written `<precondition cref="ArgumentException" condition="true">Erase all inherited preconditions.</precondition>`. Its exception is never thrown, but code that uses the data model and lists the exceptions of the preconditions, without evaluating their conditions, includes it.

Note: How the inherited member is found, and what happens in special cases such as an inheritance cycle or a member that is not named, are outside the scope of this document.

### Type Contract Description

Class name: `TypeContract`.

| Member Name | Type | Comment |
| ----------- | ---- | ------- |
| `Signature` | `String` | The declaring type signature, including its namespace and name. See the [Declaring Type Signature](#declaring-type-signature) section. |
| `Invariants` | Collection of `Invariant` items | The list of invariants in the declaring type. It can be empty. |
| `Methods` | Collection of `MethodContract` items | The list of methods in the declaring type, including constructors, static constructors, finalizers and operators. It can be empty (some types do not have methods). |
| `Properties` | Collection of `PropertyContract` items | The list of properties (and indexers) in the declaring type. It can be empty (some types do not have properties). |

### Namespace Contract Description

Class name: `NamespaceContract`.

| Member Name | Type | Comment |
| ----------- | ---- | ------- |
| `Namespace` | `String` | The namespace qualified name. See the [Namespace Qualified Name](#namespace-qualified-name) section. |
| `Types` | Collection of `TypeContract` items | The list of declaring types in the namespace. It can be empty (some namespaces may contain only enums, for instance). |

### Assembly Contract Description

Class name: `AssemblyContract`.

| Member Name | Type | Comment |
| ----------- | ---- | ------- |
| `Hash` | `String` | The hash of the documentation file from which this object was created. It can be the empty string. |
| `Name` | `String` | The assembly name. Used as a fallback when the hash comparison fails. It can be the empty string. |
| `Version` | `String` | The assembly version. Used as a fallback when the hash comparison fails. It can be the empty string. |
| `Namespaces` | Collection of `NamespaceContract` items | The list of namespaces in the assembly. It can be empty. |

Note: `Hash`, `Name` and `Version` are used when trying to find two closely related `AssemblyContract` objects. How they are populated and how they are compared are not described here.

## String Format Descriptions

Unless specified otherwise, there is no whitespace in the strings whose formats are specified in this section.

### Type Parameter Counts and Indexes

When a number of type parameters, or the index of a type parameter, is specified to follow a backtick (or two backticks), the following rules apply:
+ A count is written with digits `0` to `9` only, without leading zeroes, is greater than zero and fits in a C# `int`.
+ An index follows the same rules, except that zero is allowed, written as the single digit `0`.

An index that follows two backticks is less than the number of type parameters of the method. Properties and indexers have no type parameters, so a property signature never contains an index that follows two backticks.

An index that follows one backtick is less than the total number of type parameters of the declaring type and of all the types that contain it. These type parameters are numbered in a single sequence, starting with those of the outermost containing type, the type parameters of each type in the order of their declaration. For example, in the type `Outer<T>.Inner<U>`, `` `0`` is `T` and `` `1`` is `U`. In a type nested in `Outer<T>.Inner<U>` that declares no type parameters, these indexes are the same.

Note: this total is the sum of the counts in the type name of the declaring type, as specified in the [Type Name](#type-name) section: the containing types that are not part of the type name are not generic. The type name of the declaring type is not part of a method or property signature, so a method or property signature that contains an index after a single backtick cannot be fully validated in isolation.

### Identifiers

A string is a valid identifier if it meets all of the following conditions:
+ It contains at least one character.
+ Its first character is a start character.
+ All its other characters are part characters.

Characters are the UTF-16 code units of the string, each of them tested separately. The Unicode category of a character is the value returned by `char.GetUnicodeCategory` of the .NET 10 runtime for that character.

No normalization is applied to the string.

A start character is the underscore (`_`), or a character in one of these Unicode categories:
+ `UppercaseLetter`
+ `LowercaseLetter`
+ `TitlecaseLetter`
+ `ModifierLetter`
+ `OtherLetter`
+ `LetterNumber`

A part character is a start character, or a character in one of these Unicode categories:
+ `DecimalDigitNumber`
+ `ConnectorPunctuation`
+ `NonSpacingMark`
+ `SpacingCombiningMark`
+ `Format`

Note: these rules apply to names as they appear in assembly metadata and in documentation files, not as they are written in C# source code. They are the same as the rules of the `SyntaxFacts.IsValidIdentifier` method of the C# compiler. As a result:
+ A C# keyword such as `class` is a valid identifier.
+ A name that starts with `@` is not a valid identifier. In source code, `@` is only a prefix that allows a keyword to be used as a name, and is not part of the name.
+ A Unicode escape sequence such as `\u0041` is not a valid identifier, because the backslash is not a part character.
+ A name that contains a character outside the Basic Multilingual Plane is not a valid identifier, because that character is made of two surrogate code units and neither is a start or part character.
+ The constructor names `#ctor` and `#cctor` are not valid identifiers. Formats that accept them, such as the method signature, say so explicitly.

### Namespace Qualified Name

A namespace qualified name is a string that represents the full name of a namespace. It consists of one or more valid identifiers, as specified in the [Identifiers](#identifiers) section, separated by dots.

Example: `System.Collections.Generic`.

Note: as a result, a namespace qualified name is never the empty string, does not start or end with a dot, and does not contain two consecutive dots. It does not contain an alias qualifier such as `global::`, since the colon is not a part character.

### Type Name

A type name is a string that represents the name of a type, including the types that contain it if it is nested. It consists of one or more type segments separated by dots, from the outermost containing type to the type itself. Each type segment is a valid identifier, as specified in the [Identifiers](#identifiers) section, followed, if that type declares type parameters, by a backtick and the number of type parameters it declares, as specified in the [Type Parameter Counts and Indexes](#type-parameter-counts-and-indexes) section. This number does not include the type parameters of the containing types.

If a type name has more than one type segment, its first type segment is followed by a backtick and a number of type parameters.

Examples:

| C# type | Namespace qualified name | Type name |
| ------- | ------------------------ | --------- |
| `System.Collections.Generic.List<T>` | `System.Collections.Generic` | ```List`1``` |
| `Ns.Outer<T>.Inner<U>` | `Ns` | ```Outer`1.Inner`1``` |
| `Ns.Outer<T>.Plain` | `Ns` | ```Outer`1.Plain``` |
| `Ns.NonGenericOuter.Nested` | `Ns.NonGenericOuter` | `Nested` |
| `Ns.NonGenericOuter.Outer<T>.Plain` | `Ns.NonGenericOuter` | ```Outer`1.Plain``` |

Note: the documentation IDs that the C# compiler writes do not tell a containing type from a namespace when the containing type is not generic: `Ns.NonGenericOuter.Nested` is written the same way whether `NonGenericOuter` is a namespace or a type. The rule above makes the split between the namespace and the type name unique: the type name starts at the first type segment that declares type parameters, or is the last type segment if none does. As a consequence, the containing types that come before the first generic one are represented as part of the namespace.

### Method Signature

A method signature is a string that represents the name of a method, its parameters and their types. It consists of the following parts, in order:
+ A method identifier part, which is one of:
  * A valid identifier, as specified in the [Identifiers](#identifiers) section.
  * The literal `#ctor` if the method is a constructor, or `#cctor` if it is a static constructor.
  * An explicit implementation name if the method is an explicit implementation of an interface method, as specified in the [Explicit Interface Implementations](#explicit-interface-implementations) section.
+ If the method is generic, two backticks followed by the number of type parameters it takes, as specified in the [Type Parameter Counts and Indexes](#type-parameter-counts-and-indexes) section. A constructor or a static constructor is never generic.
+ If the method accepts parameters, a left parenthesis followed by a comma-separated list of the parameters, each written as specified in the [Parameters](#parameters) section, followed by a right parenthesis. A static constructor never accepts parameters.
+ If the method identifier part is `op_Implicit`, `op_Explicit` or `op_CheckedExplicit`, a tilde (`~`) followed by the return type of the method, written as a parameter type as specified in the [Parameter Types](#parameter-types) section. This part is required for these three method identifier parts, and invalid for any other, including an explicit implementation name.

Note: `op_Implicit`, `op_Explicit` and `op_CheckedExplicit` are the names of conversion operators. C# allows two conversion operators that differ only by their return type, so the return type is part of their method signature. The C# compiler does not write it for an explicit implementation of a conversion operator declared in an interface, and neither does this format.

Examples:

| C# declaration | Method signature |
| -------------- | ---------------- |
| `void Clear()` | `Clear` |
| `Foo(string name)` (a constructor) | `#ctor(System.String)` |
| `void Add<T>(T item, List<T> list)` | ```Add``1(``0,System.Collections.Generic.List{``0})``` |
| `bool TryParse(string text, out int value)` | `TryParse(System.String,System.Int32@)` |
| `void Fill(int[] row, in double[,] grid)` | `Fill(System.Int32[],System.Double[0:,0:]@)` |
| `void Copy(byte* source, int[][,] blocks)` | `Copy(System.Byte*,System.Int32[0:,0:][])` |
| `void Run<V>(T t, U u, V v)` (in the type `Outer<T>.Inner<U>`) | ```Run``1(`0,`1,``0)``` |
| `static Money()` (a static constructor) | `#cctor` |
| `static implicit operator decimal(Money m)` (in the type `Ns.Money`) | `op_Implicit(Ns.Money)~System.Decimal` |
| `void IDisposable.Dispose()` | `System#IDisposable#Dispose` |
| `bool IEquatable<List<T>>.Equals(List<T> other)` (in a type with a type parameter `T`) | ```System#IEquatable{System#Collections#Generic#List{T}}#Equals(System.Collections.Generic.List{`0})``` |

#### Parameters

A parameter is written as its type, as specified in the [Parameter Types](#parameter-types) section, followed by an at sign (`@`) if the parameter is passed by reference.

A parameter is passed by reference when it is declared with the `ref`, `ref readonly`, `out` or `in` modifier. The at sign is the same for all of them.

Note: C# does not allow two overloads of a method or of an indexer to differ only by these modifiers, so the method or property signature still identifies a method or an indexer. Code that needs to know which modifier a parameter is declared with must get this information from another source.

Note: the at sign can only appear at the end of a parameter, and at most once. It never appears in a type argument or before an array or pointer suffix, because only a parameter, not a type, can be passed by reference.

Note: the `params` modifier is not part of the method or property signature. A `params` parameter is written according to its type, for example as an array.

#### Parameter Types

A parameter type is written as a base type followed by zero or more suffixes.

The base type is either:
+ One of the type parameters of the declaring type. In that case, the base type is written as one backtick followed by the zero-based index of the type parameter, as specified in the [Type Parameter Counts and Indexes](#type-parameter-counts-and-indexes) section.
+ One of the type parameters of the method. In that case, the base type is written as two backticks followed by the zero-based index of the type parameter, as specified in the [Type Parameter Counts and Indexes](#type-parameter-counts-and-indexes) section.
+ Some other type (including built-in types), specified as follows:
  * The qualified name of the namespace in which the type is defined, as specified in the [Namespace Qualified Name](#namespace-qualified-name) section.
  * A dot.
  * One or more type segments separated by dots, from the outermost containing type to the type itself. Each type segment is a valid identifier, as specified in the [Identifiers](#identifiers) section, followed, if that type declares type parameters, by a left curly bracket, a comma-separated list of the type arguments of these type parameters, each written as a parameter type according to the rules of this section, and a right curly bracket.
  * As in the [Type Name](#type-name) section, if there is more than one type segment, the first one is followed by type arguments.

For example, the C# type `Dictionary<int, string>.KeyCollection` is written `System.Collections.Generic.Dictionary{System.Int32,System.String}.KeyCollection`.

Each suffix is either:
+ An asterisk (`*`), for a pointer to the type written before it.
+ An array suffix, for an array whose elements are of the type written before it:
  * For a single-dimensional array, `[]`.
  * For a multidimensional array of rank *n*, where *n* is 2 or more, a left square bracket, followed by *n* occurrences of `0:` separated by commas, followed by a right square bracket. For example, `[0:,0:]` for rank 2 and `[0:,0:,0:]` for rank 3.

Each suffix applies to the base type and to all the suffixes before it. As a result, the suffixes of a jagged array are written in the reverse order of C# source code: the C# type `int[][,]`, a single-dimensional array whose elements are two-dimensional arrays, is written `System.Int32[0:,0:][]`. Pointers follow the same rule: the C# type `int*[]`, an array of pointers, is written `System.Int32*[]`.

Note: these rules follow the format of the documentation IDs that the C# compiler writes to documentation files. In particular, `0:` is the lower bound of a dimension, which is always zero for C# arrays. The general documentation ID format also allows other lower bounds and dimension sizes, such as `[1:5]`, but this format does not: each dimension of a multidimensional array is written exactly `0:`, and a single-dimensional array is written exactly `[]`, never `[0:]`.

#### Explicit Interface Implementations

An explicit implementation name consists of the following parts, in order:
+ The name of the implemented interface, written in the encoding specified below.
+ A number sign (`#`).
+ The identifier of the implemented method or property, a valid identifier as specified in the [Identifiers](#identifiers) section. For an indexer, this is its name as described in the [Property Signature](#property-signature) section.

This encoding is the one the C# compiler uses in documentation IDs. It is close to C# source code, and differs from the one specified in the [Parameter Types](#parameter-types) section. A type is written as a base type followed by zero or more suffixes, and the base type is either:
+ A named type, written as its namespace qualified name and its type segments, as specified in the [Type Name](#type-name) section, with each dot replaced by a number sign (`#`). A type segment of a type that declares type parameters is not followed by a backtick and a count, but by a left curly bracket, a comma-separated list of the type arguments of these type parameters, each written in this encoding, and a right curly bracket. As in the [Type Name](#type-name) section, if there is more than one type segment, the first one is followed by type arguments.
+ A type parameter of the declaring type or of one of the types that contain it, written as its name, as declared in source code. This is a valid identifier.

Each suffix is either:
+ A question mark (`?`), for a nullable value type whose underlying type is the type written before it.
+ An array suffix, for an array whose elements are of the type written before it: `[]` for a single-dimensional array, or, for a multidimensional array of rank *n*, a left square bracket, followed by *n* - 1 commas, followed by a right square bracket. For example, `[,]` for rank 2.

As in the [Parameter Types](#parameter-types) section, each suffix applies to the base type and to all the suffixes before it: the C# type `int[][,]` is written `System#Int32[,][]`.

The name of the implemented interface is always a named type without suffixes. Only its type arguments can be type parameters or have suffixes.

Examples:

| C# interface | Encoding |
| ------------ | -------- |
| `System.IDisposable` | `System#IDisposable` |
| `IComparer<KeyValuePair<int, T>>` | `System#Collections#Generic#IComparer{System#Collections#Generic#KeyValuePair{System#Int32,T}}` |
| `IEquatable<int?[]>` | `System#IEquatable{System#Int32?[]}` |
| `IEquatable<(int, T)>` | `System#IEquatable{System#ValueTuple{System#Int32,T}}` |
| `Ns.Host<string>.IInner<T>` | `Ns#Host{System#String}#IInner{T}` |

Note: the type arguments of the interface are separated by commas, so an explicit implementation name can contain commas. They are always between curly brackets, which tells them apart from the commas that separate the parameters of the method or indexer.

Note: nullable reference types are written without a question mark: `IEquatable<string?>` is written `System#IEquatable{System#String}`.

Note: when the source code uses the `nint` or `nuint` keyword in a type argument, the C# compiler writes it as is, for example `System#IEquatable{nint}`, rather than `System#IntPtr`. Since `nint` and `nuint` are valid identifiers, these names are accepted as if they were type parameters. As a result, the same interface can be written in two ways, depending on the source code. The data model does not check that a name is the name of a type parameter, and does not normalize these names.

### Property Signature

A property signature is a string that represents the name of a property and, for an indexer, its parameters and their types. It consists of the following parts, in order:
+ A property identifier part, which is one of:
  * A valid identifier, as specified in the [Identifiers](#identifiers) section. For an indexer, this is the name the C# compiler gives it: `Item`, or the name given with the `System.Runtime.CompilerServices.IndexerNameAttribute` attribute.
  * An explicit implementation name if the property is an explicit implementation of an interface property or indexer, as specified in the [Explicit Interface Implementations](#explicit-interface-implementations) section.
+ If the property is an indexer, a left parenthesis followed by a comma-separated list of the parameters, each written as specified in the [Parameters](#parameters) section, followed by a right parenthesis. An indexer always has at least one parameter, and a property that is not an indexer has none.

Properties and indexers have no type parameters: a property signature is never followed by two backticks and a count, and a parameter type in a property signature never refers to a type parameter with two backticks.

Note: the type of the property is not part of its signature. C# does not allow two properties, or two indexers with the same parameter types, to differ only by their type.

Note: a property signature without parameters has the same format as the signature of a method without parameters. The context tells them apart: the `Signature` member of a `PropertyContract` object is a property signature, and the `Signature` member of a `MethodContract` object is a method signature. A `FullMemberName` object can contain either (see the [Full Member Name Description](#full-member-name-description) section).

Examples:

| C# declaration | Property signature |
| -------------- | ------------------ |
| `int Count { get; }` | `Count` |
| `static string Default { get; set; }` | `Default` |
| `string this[int index] { get; }` | `Item(System.Int32)` |
| `[IndexerName("Chars")] char this[int index] { get; }` | `Chars(System.Int32)` |
| `int this[T key, string[] path] { get; set; }` (in a type with a type parameter `T`) | ```Item(`0,System.String[])``` |
| `int ICollection.Count { get; }` | `System#Collections#ICollection#Count` |
| `object IList.this[int index] { get; set; }` | `System#Collections#IList#Item(System.Int32)` |

### Declaring Type Signature

A declaring type signature is a string that represents the name of a declaring type. It consists of the following parts, in order:
+ The qualified name of the namespace in which the declaring type is defined, as specified in the [Namespace Qualified Name](#namespace-qualified-name) section. This is identical to the `Namespace` member of a `FullTypeName` object.
+ A dot.
+ The type name of the declaring type, as specified in the [Type Name](#type-name) section. This is identical to the `TypeName` member of a `FullTypeName` object.

Examples: ```System.Collections.Generic.List`1```, ```Ns.Outer`1.Inner`1```.

[data-model-extensions-spec]: https://github.com/C-Sharp-V/DataModelExtensions/blob/master/Doc/DataModelExtensions-Specification.md
