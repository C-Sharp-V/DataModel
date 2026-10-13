# Data Model - Specification

This is the specification document for the data model used in C#V components.

## Summary

This section is informative only and provides context.

C#V components (a documentation parser tool, an analyzer, a compiler, and more) share data and represent it internally as classes. To ensure that all components use the same data format, they import these classes from a shared assembly, which is specified here.

## Architecture

The data model is a .NET assembly targeting .NET 10. It contains a set of public classes representing data. Unless specified otherwise, all instances of these classes are immutable:
+ They are `record` types with a custom implementation of `Equals` that uses `SequenceEqual` to compare collections. The definition of how items are ordered in these collections is outside the scope of this document. Duplicates (items that are equal according to `Equals`) are allowed, and whether that makes the collection valid or invalid is decided case by case, which is outside the scope of this document.
+ A custom implementation of `GetHashCode` is also defined to match the implementation of `Equals`.
+ Collections use either `ImmutableArray<T>` or `ImmutableList<T>`, depending on implementation considerations such as performance. When `ImmutableArray<T>` is used, the collection is either `ImmutableArray<T>.Empty` or not empty, but never the `default` value for that type.

Unless specified otherwise, all reference types, including `String`, are non-nullable.

All classes are grouped in the `CSharpV.Models` namespace.

If a member is of type `String` and expected to contain a value in a specific format (a qualified name, for instance), the data model does not attempt to validate the string when it is populated. Instead, any code reading the member must validate its content before using it. A set of extensions, described in [this specification][data-model-extensions-spec], is provided for this purpose.

The same applies when different strings are expected to hold the same value (the same namespace, for instance): the data model does not check that they are consistent.

### JSON Deserialization

An instance of any class of the data model can be obtained by deserializing a file in JSON format with the `System.Text.Json` deserializer. No custom converter is needed. A source-generated `JsonSerializerContext` may be required, for instance when the deserializing code is published with Native AOT.

In the JSON file, an object represents an instance of a class and has one property per member of that class, with the name of the member. A collection is represented by a JSON array.

The code that implements the data model must allow this deserialization. In particular, when the property for a member is missing from the JSON file, deserialization succeeds and the member is initialized according to its type:
+ A `String` member is initialized with the empty string.
+ A collection member is initialized with an empty collection.
+ A `Boolean` member is initialized with `false`.
+ A member that can be null is initialized with `null`.
+ A member whose type is a class of the data model, and that cannot be null, is initialized with an instance of that class whose members are themselves initialized according to these rules.

A property that is present with the value `null` is handled as if it were missing, unless the member is a collection. For a collection member, the value `null` is invalid: deserialization fails and no instance is returned.

As a result, an instance obtained from deserialization offers the same guarantees as an instance created with a constructor: a member of a non-nullable reference type is never `null`, and a collection of type `ImmutableArray<T>` is never the `default` value for that type.

An instance obtained from deserialization can be invalid because of its content: a string that is empty or does not follow the expected format, strings that are not consistent with each other, or a combination of members described as invalid in this document. These are the same cases as for an instance created with a constructor, and they are handled the same way: the data model does not check them.

## Limitations

This specification does not cover every C# construct. Any construct that this data model cannot represent, such as nested types or types outside a namespace, must be considered unsupported by the entire framework that uses it. How this is handled is outside the scope of this document.

In particular, this data model covers classes, structs, records and interfaces, but only their methods, not their events or properties. It covers ordinary methods and non-static constructors. Operators, finalizers, static constructors and property, indexer and event accessors are not covered. When it comes to parameters in a method, arrays, `ref`/`out`/`in` specifiers, and pointers are unsupported.

In the rest of this document, a *declaring type* is a class, struct, record or interface.

### Full Names

This data model assumes that a namespace and a type name together identify a type uniquely across all assemblies. C# uses extern aliases to tell apart types that share a full name; this data model does not support them.

## Data Format Descriptions

### Versioning

This is the specification of version 1.0 of the data model. Future versions must update the version number as follows:
+ If classes are added, only the minor version number is incremented.
+ If existing classes are modified or removed, the major version number is incremented and the minor version number is reset to zero. Changes to comments do not count. Changes to string formats count as a modification of a class.

It is up to assemblies using the data model to store the version they used along with data, and to specify which version is used during data exchange.

### Full Type Name Description

Class name: `FullTypeName`.

| Member Name   | Type | Comment |
| -------- | ------- | ------- |
| `Namespace` | `String` | The namespace qualified name. See the [Namespace Qualified Name](#namespace-qualified-name) section. |
| `TypeName` | `String` | The type name. See the [Type Name](#type-name) section. |

### Full Method Name Description

Class name: `FullMethodName`.

| Member Name   | Type | Comment |
| -------- | ------- | ------- |
| `Namespace` | `String` | The namespace qualified name. See the [Namespace Qualified Name](#namespace-qualified-name) section. |
| `TypeName` | `String` | The type name. See the [Type Name](#type-name) section. |
| `Signature` | `String` | The method signature, including its name and parameter types. See the [Method Signature](#method-signature) section. |

### Method Precondition Description

Class name: `Precondition`.

| Member Name   | Type | Comment |
| -------- | ------- | ------- |
| `Condition` | `String` | The string representation of the C# boolean expression that must be true for a call to the method to be valid. |
| `Exception` | `FullTypeName`  | The full type name of the exception the method throws if the condition is not met. |
| `Description` | `String`  | A user-friendly description of the precondition in plain text. It can be the empty string. |

Note: `Condition` is validated by a C# compiler; that validation is outside the scope of this document. The empty string, though, is invalid.

### Method Postcondition Description

Class name: `Postcondition`.

| Member Name   | Type | Comment |
| -------- | ------- | ------- |
| `Condition` | `String` | The string representation of the C# boolean expression that is true when the method returns. |
| `Description` | `String`  | A user-friendly description of the postcondition in plain text. It can be the empty string. |

Note: `Condition` is validated by a C# compiler; that validation, or how the expression refers to the returned value, is outside the scope of this document. The empty string, though, is invalid.

### Method Contract Description

Class name: `MethodContract`.

| Member Name   | Type | Comment |
| -------- | ------- | ------- |
| `Signature` | `String` | The method signature, including its name and parameter types. See the [Method Signature](#method-signature) section. |
| `InheritDoc` | `FullMethodName` | **This member can be null**. The full name of the method whose documentation is inherited. If `null`, nothing is inherited. |
| `Preconditions` | Collection of `Precondition` items | The list of the method's preconditions. It can be empty. |
| `Postconditions` | Collection of `Postcondition` items | The list of the method's postconditions. It can be empty. |
| `Exceptions` | Collection of `FullTypeName` items | The list of exceptions the method can throw that are not already listed in `Preconditions`. It can be empty, and it is not necessarily exhaustive. |
| `NoThrow` | `Boolean` | `true` if the method is known not to throw exceptions other than those associated with preconditions; otherwise `false`. |

Note: If `NoThrow` is `true` and `Exceptions` is not empty, the `MethodContract` object is invalid, but the data model does not check this. If `NoThrow` is `false`, the list of exceptions in the `Exceptions` member may be incomplete (the method could throw other exceptions). If `InheritDoc` is not `null`, `NoThrow` is `false` (see below) and has no meaning of its own; the value is inherited.

Note: If `InheritDoc` is not `null` and any of `Preconditions`, `Postconditions` or `Exceptions` is not empty, or `NoThrow` is `true`, the `MethodContract` object is invalid, but the data model does not check this.

Note: Because full type names are assumed to be unique across assemblies, the `FullMethodName` object is sufficient to uniquely specify a method.

Note: How `InheritDoc` is resolved, and what happens in special cases such as an inheritance cycle, are outside the scope of this document.

### Type Contract Description

Class name: `TypeContract`.

| Member Name   | Type | Comment |
| -------- | ------- | ------- |
| `Signature` | `String` | The declaring type signature, including its namespace and name. See the [Declaring Type Signature](#declaring-type-signature) section. |
| `Methods` | Collection of `MethodContract` items | The list of methods in the declaring type. It can be empty (some types do not have methods). |

### Namespace Contract Description

Class name: `NamespaceContract`.

| Member Name   | Type | Comment |
| -------- | ------- | ------- |
| `Namespace` | `String` | The namespace qualified name. See the [Namespace Qualified Name](#namespace-qualified-name) section. |
| `Types` | Collection of `TypeContract` items | The list of declaring types in the namespace. It can be empty (some namespaces may contain only enums, for instance). |

### Assembly Contract Description

Class name: `AssemblyContract`.

| Member Name   | Type | Comment |
| -------- | ------- | ------- |
| `Hash` | `String` | The hash of the documentation file from which this object was created. It can be the empty string. |
| `Name` | `String` | The assembly name. Used as a fallback when the hash comparison fails. It can be the empty string. |
| `Version` | `String` | The assembly version. Used as a fallback when the hash comparison fails. It can be the empty string. |
| `Namespaces` | Collection of `NamespaceContract` items | The list of namespaces in the assembly. It can be empty. |

Note: `Hash`, `Name` and `Version` are used when trying to find two closely related `AssemblyContract` objects. How they are populated and how they are compared are not described here.

## String Format Descriptions

Unless specified otherwise, there is no whitespace in the strings whose formats are specified in this section.

### Identifiers

In this document, an *identifier* is the name of a C# identifier as it appears in assembly metadata, without the `@` prefix that C# uses to allow a keyword as an identifier. The prefix is removed before an identifier is stored in the data model, so no string specified in this section contains it. As a consequence, a C# keyword such as `class` is a valid identifier here.

The exact rules for a valid identifier are defined in the [extensions specification][data-model-extensions-spec], and implemented by the `IsValidIdentifier` method described there.

### Namespace Qualified Name

A namespace qualified name is a string that represents the full name of a namespace, as specified in the C# language specification by this ANTLR grammar excerpt:

```
qualified_identifier
    : identifier ('.' identifier)*
    ;
```

Each `identifier` is a valid identifier as specified in the [Identifiers](#identifiers) section.

It does not contain any alias, extern, static or global prefix. It has the same format as the name that follows the `namespace` keyword in a C# namespace declaration.

### Type Name

A type name is a string that represents the name of a type. It is a valid identifier as specified in the [Identifiers](#identifiers) section, followed, for a generic type, by a backtick and the number of type parameters.

### Method Signature

A method signature is a string that represents the name of a method, its parameters and their types. It consists of the following parts, in order:
+ A method identifier part, which is a valid identifier as specified in the [Identifiers](#identifiers) section or, if the method is a constructor, the literal `#ctor`.
+ If the method is generic, two backticks followed by the number of type parameters it takes.
+ If the method accepts parameters, a left parenthesis followed by a comma-separated list of the parameter types, followed by a right parenthesis.

Each parameter type is either:
+ One of the type parameters of the declaring type. In that case, the parameter type is written as one backtick followed by the zero-based index of the type parameter.
+ One of the type parameters of the method. In that case, the parameter type is written as two backticks followed by the zero-based index of the type parameter.
+ Some other type (including built-in types), specified as follows:
  * The qualified name of the namespace in which the type is defined.
  * A dot.
  * The type identifier, a valid identifier as specified in the [Identifiers](#identifiers) section.
  * If the type is generic, a left curly bracket followed by a comma-separated list of its type arguments (each written according to the rules of this section), followed by a right curly bracket.

### Declaring Type Signature

A declaring type signature is a string that represents the name of a declaring type. It consists of the following parts, in order:
+ The qualified name of the namespace in which the declaring type is defined. This is identical to the `Namespace` member of a `FullTypeName` object.
+ A dot.
+ The declaring type identifier, a valid identifier as specified in the [Identifiers](#identifiers) section. If the declaring type is generic, a backtick followed by the number of type parameters it takes. This is identical to the `TypeName` member of a `FullTypeName` object.

[data-model-extensions-spec]: https://github.com/C-Sharp-V/DataModelExtensions/blob/master/Doc/DataModelExtensions-Specification.md
