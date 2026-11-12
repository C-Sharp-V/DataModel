# Data Model

C#V components (a documentation parser tool, an analyzer, a compiler, and more) share data and represent it internally as classes. To ensure that all components use the same data format, they import these classes from this package.

The package contains the `CSharpV.DataModel` assembly, with the classes of the data model and `DataModelJsonContext`, the source-generated context used to read and write the data model in JSON. Both use the `CSharpV.Models` namespace. The context is optional: reflection-based serialization produces the same JSON.
