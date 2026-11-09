# Data Model

C#V components (a documentation parser tool, an analyzer, a compiler, and more) share data and represent it internally as classes. To ensure that all components use the same data format, they import these classes from this package.

The package contains two assemblies: `CSharpV.DataModel`, with `DataModelJsonContext`, the source-generated context used to read and write the data model in JSON, and `CSharpV.DataModel.Models`, with the classes of the data model. Both use the `CSharpV.Models` namespace. Serialize and deserialize with this context, or with its options, so that enum values are written by name.
