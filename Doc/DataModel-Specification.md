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

### JSON Serialization and Deserialization

An instance of any class of the data model can be obtained by deserializing a file in JSON format with the `System.Text.Json` deserializer. No custom converter is needed.

The assembly provides a public source-generated `JsonSerializerContext`, named `DataModelJsonContext` and placed in the `CSharpV.Models` namespace, that covers every class of the data model. Code that cannot use reflection-based serialization or deserialization, for instance because it is published with Native AOT, can use this context instead of declaring its own. The rules of this section apply in the same way whether serialization and deserialization use reflection or this context.

Serializing an instance of a class of the data model, with or without this context, produces JSON in the format described below, and deserializing that JSON produces an instance equal to the original one.

In the JSON file, an object represents an instance of a class and has one property per member of that class, with the name of the member. Static members, such as the `Empty` instances described below, are not represented. A collection is represented by a JSON array.

The code that implements the data model must allow this deserialization. In particular, when the property for a member is missing from the JSON file, deserialization succeeds and the member is initialized according to its type:
+ A `String` member is initialized with the empty string.
+ A collection member is initialized with an empty collection.
+ A `Boolean` member is initialized with `false`.
+ A member that can be null is initialized with `null`.
+ A member whose type is a class of the data model, and that cannot be null, is initialized with an instance of that class whose members are themselves initialized according to these rules.

A property that is present with the value `null` is handled as if it were missing, unless the member is a collection. For a collection member, the value `null` is invalid: deserialization fails and no instance is returned.

As a result, an instance obtained from deserialization offers the same guarantees as an instance created in code: a member of a non-nullable reference type is never `null`, and a collection of type `ImmutableArray<T>` is never the `default` value for that type.

An instance obtained from deserialization can be invalid because of its content: a string that is empty or does not follow the expected format, strings that are not consistent with each other, or a combination of members described as invalid in this document. These are the same cases as for an instance created with a constructor, and they are handled the same way: the data model does not check them.

### Empty Instances

Every class of the data model has a public static read-only property named `Empty`, of the type of that class, that always returns the same instance. Code can use it instead of `null` when it needs an instance of the class but has no data for it.

The members of an `Empty` instance are initialized according to the rules used for a property missing from a JSON file, described in the previous section:
+ A `String` member is the empty string.
+ A collection member is an empty collection.
+ A `Boolean` member is `false`.
+ A member that can be null is `null`.
+ A member whose type is a class of the data model, and that cannot be null, is equal to the `Empty` instance of that class.

As a result, an `Empty` instance is equal to the instance obtained by deserializing an empty JSON object into the same class.

Because empty strings are invalid in most members, `Empty` instances are invalid, with two exceptions: `AssemblyContract.Empty`, whose members can all be empty, and `FullMethodName.Empty` when it is the value of the `InheritDoc` member of a `MethodContract` object (see the [Method Contract Description](#method-contract-description) section). The data model does not check this, in the same way as for any other instance.

## Limitations

This specification does not cover every C# construct. Any construct that this data model cannot represent, such as nested types or types outside a namespace, must be considered unsupported by the entire framework that uses it. How this is handled is outside the scope of this document.

In particular, this data model covers classes, structs, records and interfaces, but only their methods, not their events or properties. It covers ordinary methods and non-static constructors. Operators, finalizers, static constructors and property, indexer and event accessors are not covered. Method parameters can be arrays, pointers, and parameters passed by reference (see the [Method Signature](#method-signature) section), but parameters whose type is or contains a function pointer, such as `delegate*<int, void>` or `delegate*<void>[]`, are unsupported.

In the rest of this document, a *declaring type* is a class, struct, record or interface.

### Full Names

This data model assumes that a namespace and a type name together identify a type uniquely across all assemblies. C# uses extern aliases to tell apart types that share a full name; this data model does not support them.

## Data Format Descriptions

### Versioning

This is the specification of version 1.2 of the data model. Future versions must update the version number as follows:
+ If classes are added, static members are added to existing classes, or string formats are changed in a non-breaking way, only the minor version number is incremented. Static members are not part of the JSON format, so adding them does not change how data is exchanged.
+ If existing classes are otherwise modified or removed, the major version number is incremented and the minor version number is reset to zero. Changes to comments do not count. Breaking changes to string formats count as a modification of a class.

Version 1.1 adds the `Empty` static instances described in the [Empty Instances](#empty-instances) section.

Version 1.2 extends the method signature format to support arrays, pointers and parameters passed by reference, as described in the [Method Signature](#method-signature) section. Every method signature that is valid in version 1.1 is still valid, and represents the same method.

It is up to assemblies using the data model to store the version they used along with data, and to specify which version is used during data exchange.

### Full Type Name Description

Class name: `FullTypeName`.

| Member Name | Type | Comment |
| ----------- | ---- | ------- |
| `Namespace` | `String` | The namespace qualified name. See the [Namespace Qualified Name](#namespace-qualified-name) section. |
| `TypeName` | `String` | The type name. See the [Type Name](#type-name) section. |

### Full Method Name Description

Class name: `FullMethodName`.

| Member Name | Type | Comment |
| ----------- | ---- | ------- |
| `Namespace` | `String` | The namespace qualified name. See the [Namespace Qualified Name](#namespace-qualified-name) section. |
| `TypeName` | `String` | The type name. See the [Type Name](#type-name) section. |
| `Signature` | `String` | The method signature, including its name and parameter types. See the [Method Signature](#method-signature) section. |

### Method Precondition Description

Class name: `Precondition`.

| Member Name | Type | Comment |
| ----------- | ---- | ------- |
| `Condition` | `String` | The string representation of the C# boolean expression that must be true for a call to the method to be valid. |
| `Exception` | `FullTypeName`  | The full type name of the exception the method throws if the condition is not met. |
| `Description` | `String`  | A user-friendly description of the precondition in plain text. It can be the empty string. |

Note: `Condition` is validated by a C# compiler; that validation is outside the scope of this document. The empty string, though, is invalid.

### Method Postcondition Description

Class name: `Postcondition`.

| Member Name | Type | Comment |
| ----------- | ---- | ------- |
| `Condition` | `String` | The string representation of the C# boolean expression that is true when the method returns. |
| `Description` | `String`  | A user-friendly description of the postcondition in plain text. It can be the empty string. |

Note: `Condition` is validated by a C# compiler; that validation, or how the expression refers to the returned value, is outside the scope of this document. The empty string, though, is invalid.

### Method Contract Description

Class name: `MethodContract`.

| Member Name | Type | Comment |
| ----------- | ---- | ------- |
| `Signature` | `String` | The method signature, including its name and parameter types. See the [Method Signature](#method-signature) section. |
| `InheritDoc` | `FullMethodName` | **This member can be null**. The full name of the method whose documentation is inherited. If `null`, nothing is inherited. If `FullMethodName.Empty`, the documentation is inherited from a method that is not named (see below). |
| `Preconditions` | Collection of `Precondition` items | The list of the method's preconditions. It can be empty. |
| `Postconditions` | Collection of `Postcondition` items | The list of the method's postconditions. It can be empty. |
| `Exceptions` | Collection of `FullTypeName` items | The list of exceptions the method can throw, other than through its preconditions. It can contain exceptions that are also listed in `Preconditions`. It can be empty, and it is not necessarily exhaustive. |
| `NoThrow` | `Boolean` | `true` if the method is known not to throw exceptions other than those associated with preconditions; otherwise `false`. |

Note: If `NoThrow` is `true` and `Exceptions` is not empty, the `MethodContract` object is invalid, but the data model does not check this. If `NoThrow` is `false`, the list of exceptions in the `Exceptions` member may be incomplete (the method could throw other exceptions). If `InheritDoc` is not `null`, `NoThrow` is `false` (see below) and has no meaning of its own; the value is inherited.

Note: If `InheritDoc` is not `null` and any of `Preconditions`, `Postconditions` or `Exceptions` is not empty, or `NoThrow` is `true`, the `MethodContract` object is invalid, but the data model does not check this.

Note: Because full type names are assumed to be unique across assemblies, the `FullMethodName` object is sufficient to uniquely specify a method.

Note: `InheritDoc` can be `FullMethodName.Empty`, which is equal to a `FullMethodName` object whose `Namespace`, `TypeName` and `Signature` members are all the empty string. This value means that the documentation is inherited, but the method it is inherited from is not named, as with an empty `<inheritdoc/>` element in C# documentation comments. In JSON, it is represented by an object with these three members set to the empty string, or by an empty object. Code that uses the data model must find the inherited method itself, for example in the base class or in an implemented interface. Any other `FullMethodName` object with an empty member is invalid as a value of `InheritDoc`, and the data model does not check this.

Note: How `InheritDoc` is resolved, and what happens in special cases such as an inheritance cycle or a method that is not named, are outside the scope of this document.

### Type Contract Description

Class name: `TypeContract`.

| Member Name | Type | Comment |
| ----------- | ---- | ------- |
| `Signature` | `String` | The declaring type signature, including its namespace and name. See the [Declaring Type Signature](#declaring-type-signature) section. |
| `Methods` | Collection of `MethodContract` items | The list of methods in the declaring type. It can be empty (some types do not have methods). |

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

An index is less than the number of type parameters of the declaring type when it follows one backtick, or of the method when it follows two backticks.

Note: the number of type parameters of the declaring type is not part of a method signature, so a method signature that contains an index after a single backtick cannot be fully validated in isolation.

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
+ The constructor name `#ctor` is not a valid identifier. Formats that accept it, such as the method signature, say so explicitly.

### Namespace Qualified Name

A namespace qualified name is a string that represents the full name of a namespace. It consists of one or more valid identifiers, as specified in the [Identifiers](#identifiers) section, separated by dots.

Example: `System.Collections.Generic`.

Note: as a result, a namespace qualified name is never the empty string, does not start or end with a dot, and does not contain two consecutive dots. It does not contain an alias qualifier such as `global::`, since the colon is not a part character.

### Type Name

A type name is a string that represents the name of a type. It is a valid identifier as specified in the [Identifiers](#identifiers) section, followed, for a generic type, by a backtick and the number of type parameters, as specified in the [Type Parameter Counts and Indexes](#type-parameter-counts-and-indexes) section.

### Method Signature

A method signature is a string that represents the name of a method, its parameters and their types. It consists of the following parts, in order:
+ A method identifier part, which is a valid identifier as specified in the [Identifiers](#identifiers) section or, if the method is a constructor, the literal `#ctor`.
+ If the method is generic, two backticks followed by the number of type parameters it takes, as specified in the [Type Parameter Counts and Indexes](#type-parameter-counts-and-indexes) section. A constructor is never generic.
+ If the method accepts parameters, a left parenthesis followed by a comma-separated list of the parameters, each written as specified in the [Parameters](#parameters) section, followed by a right parenthesis.

Examples:

| C# declaration | Method signature |
| --- | --- |
| `void Clear()` | `Clear` |
| `Foo(string name)` (a constructor) | `#ctor(System.String)` |
| `void Add<T>(T item, List<T> list)` | ```Add``1(``0,System.Collections.Generic.List{``0})``` |
| `bool TryParse(string text, out int value)` | `TryParse(System.String,System.Int32@)` |
| `void Fill(int[] row, in double[,] grid)` | `Fill(System.Int32[],System.Double[0:,0:]@)` |
| `void Copy(byte* source, int[][,] blocks)` | `Copy(System.Byte*,System.Int32[0:,0:][])` |

#### Parameters

A parameter is written as its type, as specified in the [Parameter Types](#parameter-types) section, followed by an at sign (`@`) if the parameter is passed by reference.

A parameter is passed by reference when it is declared with the `ref`, `ref readonly`, `out` or `in` modifier. The at sign is the same for all of them.

Note: C# does not allow two overloads of a method to differ only by these modifiers, so the method signature still identifies a method. Code that needs to know which modifier a parameter is declared with must get this information from another source.

Note: the at sign can only appear at the end of a parameter, and at most once. It never appears in a type argument or before an array or pointer suffix, because only a parameter, not a type, can be passed by reference.

Note: the `params` modifier is not part of the method signature. A `params` parameter is written according to its type, for example as an array.

#### Parameter Types

A parameter type is written as a base type followed by zero or more suffixes.

The base type is either:
+ One of the type parameters of the declaring type. In that case, the base type is written as one backtick followed by the zero-based index of the type parameter, as specified in the [Type Parameter Counts and Indexes](#type-parameter-counts-and-indexes) section.
+ One of the type parameters of the method. In that case, the base type is written as two backticks followed by the zero-based index of the type parameter, as specified in the [Type Parameter Counts and Indexes](#type-parameter-counts-and-indexes) section.
+ Some other type (including built-in types), specified as follows:
  * The qualified name of the namespace in which the type is defined, as specified in the [Namespace Qualified Name](#namespace-qualified-name) section.
  * A dot.
  * The type identifier, a valid identifier as specified in the [Identifiers](#identifiers) section.
  * If the type is generic, a left curly bracket followed by a comma-separated list of its type arguments, each written as a parameter type according to the rules of this section, followed by a right curly bracket.

Each suffix is either:
+ An asterisk (`*`), for a pointer to the type written before it.
+ An array suffix, for an array whose elements are of the type written before it:
  * For a single-dimensional array, `[]`.
  * For a multidimensional array of rank *n*, where *n* is 2 or more, a left square bracket, followed by *n* occurrences of `0:` separated by commas, followed by a right square bracket. For example, `[0:,0:]` for rank 2 and `[0:,0:,0:]` for rank 3.

Each suffix applies to the base type and to all the suffixes before it. As a result, the suffixes of a jagged array are written in the reverse order of C# source code: the C# type `int[][,]`, a single-dimensional array whose elements are two-dimensional arrays, is written `System.Int32[0:,0:][]`. Pointers follow the same rule: the C# type `int*[]`, an array of pointers, is written `System.Int32*[]`.

Note: these rules follow the format of the documentation IDs that the C# compiler writes to documentation files. In particular, `0:` is the lower bound of a dimension, which is always zero for C# arrays. The general documentation ID format also allows other lower bounds and dimension sizes, such as `[1:5]`, but this format does not: each dimension of a multidimensional array is written exactly `0:`, and a single-dimensional array is written exactly `[]`, never `[0:]`.

### Declaring Type Signature

A declaring type signature is a string that represents the name of a declaring type. It consists of the following parts, in order:
+ The qualified name of the namespace in which the declaring type is defined, as specified in the [Namespace Qualified Name](#namespace-qualified-name) section. This is identical to the `Namespace` member of a `FullTypeName` object.
+ A dot.
+ The declaring type identifier, a valid identifier as specified in the [Identifiers](#identifiers) section. If the declaring type is generic, a backtick followed by the number of type parameters it takes, as specified in the [Type Parameter Counts and Indexes](#type-parameter-counts-and-indexes) section. This is identical to the `TypeName` member of a `FullTypeName` object.

[data-model-extensions-spec]: https://github.com/C-Sharp-V/DataModelExtensions/blob/master/Doc/DataModelExtensions-Specification.md
