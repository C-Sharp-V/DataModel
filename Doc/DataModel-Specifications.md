# Data Model - Specification

This is the specification document for the data model used in C#V components.

## Summary

This section is informative only and provides context.

C#V components (a documentation parser tool, an analyzer, a compiler, and more) share files and represent their contents internally as classes. To ensure that all components use the same data format, they import these classes from a shared assembly, which is specified here.

## Architecture

The data model is a .NET assembly targeting .NET 10. It contains a set of public classes representing data. Unless specified otherwise, all instances of these classes are immutable:
+ They are `record` types with a custom implementation of `Equals` that uses `SequenceEqual` to compare collections. Implementations using these objects must be aware of that fact, use a specific order for items and handle duplicates.
+ A custom implementation of `GetHashCode` is also defined to match the implementation of `Equals`.
+ Collections use either the `ImmutableArray<T>` type or `ImmutableList<T>` type, as appropriate, depending on implementation considerations such as speed optimization.

Unless specified otherwise all reference types are not nullable, including `String`.

All classes are grouped in the `CSharpV.Models` namespace.

If a member is of type `String` and expected to contain a value of a specific format (a qualified name for instance) the data model does not attempt to validate the string when it is set, or deserialized. Instead, any code reading the member must validate its content before using it. A set of extensions, described in [this specification](Link TBD later), is provided for this purpose.

This is also the case if different strings contain similar values (like the same namespace). The data model does not attempt to validate that the strings are consistent.

## Disclaimer

This specification does not cover all possible cases encountered in C#. If a specific case cannot be supported within this data model, like nested types, consider it unsupported by the entire framework using the data model.

## Data Format Descriptions

This is the specification of version 1.0 of the data model. Future versions must update the version number as follows:
+ More data models are added: only the minor version number is updated.
+ Some data models are modified (modifying a comment doesn't count): the major version number is updated.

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
| `Condition` | `String` | The string representation of the boolean expression that must be true for a call to the method to be valid. |
| `Exception` | `FullTypeName`  | The full type name of the exception a method can throw if the condition is not met. |
| `Description` | `String`  | The user-friendly description of the precondition. |

Note: `Condition` is subject to validation by a compiler, which is outside the scope of this document.

### Method Postcondition Description

Class name: `Postcondition`.

| Member Name   | Type | Comment |
| -------- | ------- | ------- |
| `Condition` | `String` | The string representation of the boolean expression that is true upon return of the method. |
| `Description` | `String`  | The user-friendly description of the postcondition. |

Note: `Condition` is subject to validation by a compiler, which is outside the scope of this document.

### Method Contract Description

Class name: `MethodContract`.

| Member Name   | Type | Comment |
| -------- | ------- | ------- |
| `Signature` | `String` | The method signature, including its name and parameter types. See the [Method Signature](#method-signature) section. |
| `InheritDoc` | `FullMethodName` | **This member can be null**. The full method name of the method whose documentation is inherited. If `null` nothing is inherited. |
| `Preconditions` | Collection of `Precondition` items | The list of the method's preconditions. It can be empty. |
| `Postconditions` | Collection of `Postcondition` items | The list of the method's postconditions. It can be empty. |
| `Exceptions` | Collection of `FullTypeName` items | The list of exceptions the method can throw that is not already listed in `Preconditions`. It can be empty. |
| `NoThrow` | `Boolean` | True if the method is known to not throw exceptions. |

Note: if `NoThrow` is `true` and `Exceptions` is not empty the `MethodContract` object is invalid, but this is not checked here.

Note: If `InheritDoc` is not `null` and `Preconditions`, `Postconditions` or `Exceptions` is not empty the `MethodContract` object is invalid, but this is not checked here.

### Class Contract Description

Class name: `ClassContract`.

| Member Name   | Type | Comment |
| -------- | ------- | ------- |
| `Signature` | `String` | The class signature, including its name and parameter types. See the [Class Signature](#class-signature) section. |
| `Methods` | Collection of `MethodContract` items | The list of methods in the class. It can be empty (some classes don't have methods). |

### Namespace Contract Description

Class name: `NamespaceContract`.

| Member Name   | Type | Comment |
| -------- | ------- | ------- |
| `Namespace` | `String` | The namespace qualified name. See the [Namespace Qualified Name](#namespace-qualified-name) section. |
| `Classes` | Collection of `ClassContract` items | The list of classes in the namespace. It can be empty (some namespaces don't have classes, for instance they could contain only enums). |

### Assembly Contract Description

Class name: `AssemblyContract`.

| Member Name   | Type | Comment |
| -------- | ------- | ------- |
| `Hash` | `String` | The hash of the documentation file from which this object was created. It can be the empty string. |
| `Name` | `String` | The assembly name. Used to fall back when a hash comparison fails. It can be the empty string. |
| `Version` | `String` | The assembly version. Used to fall back when a hash comparison fails. It can be the empty string. |
| `Namespaces` | Collection of `NamespaceContract` items | The list of namespaces in the assembly. It can be empty. |

Note: `Hash`, `Name` and `Version` are used to compare two `AssemblyContract` objects. How they are filled, and the comparison algorithm, is not described here.

## String Format Descriptions

### Namespace Qualified Name

A namespace qualified name is a string that represents the full name of a namespace, as specified in the C# language definition by this ANTLR grammar excerpt:

```
qualified_identifier
    : identifier ('.' identifier)*
    ;
```

It does not contain any alias, extern, static or global prefix. It is the same format as what follows `namespace` in a namespace declaration in a C# source file.

### Type Name

A type name is a string that represents the name of a type and is a valid identifier as specified in the C# language definition for a type, and, for a generic type, followed by a backtick and the number of generic parameters it takes.

### Method Signature

A method signature is a complex string that represents the name of a method, its parameters and their types. It is made with the following parts:
+ A method identifier part, which is a valid identifier as specified in the C# language definition or, if the method is a constructor, the `#ctor` part.
+ If the method is generic, a backtick followed by the number of generic parameters it takes.
+ If the method accepts parameters, a left parenthesis followed by a comma-separated list of the parameter types, followed by a right parenthesis.

Each parameter type is either:
+ One of the type parameters of the class. The parameter type is then one backtick followed by the zero-index of the type parameter.
+ One of the type parameters of the method. The parameter type is then two backticks followed by the zero-index of the type parameter.
+ Some other type, specified as follows:
  * The namespace qualified name for the namespace where the type is defined.
  * A dot.
  * The type identifier, a valid identifier as specified in the C# language definition.
  * If the type is generic, a left curly bracket followed by a comma-separated list of its own parameter types, followed by a right curly bracket.

### Class Signature

A class signature is a string that represents the name of a class. It is made with the following parts:
+ The namespace qualified name for the namespace where the class is defined.
+ A dot.
+ The class identifier, a valid identifier as specified in the C# language definition.
+ If the class is generic, a backtick followed by the number of generic parameters it takes.
