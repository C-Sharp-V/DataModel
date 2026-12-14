# Data Model

[![Build status](https://ci.appveyor.com/api/projects/status/gw1cauhfbjdks4bq?svg=true)](https://ci.appveyor.com/project/dlebansais/datamodel)
[![codecov](https://codecov.io/gh/C-Sharp-V/DataModel/graph/badge.svg?token=UHT97XE7TQ)](https://codecov.io/gh/C-Sharp-V/DataModel)
[![CodeFactor](https://www.codefactor.io/repository/github/c-sharp-v/datamodel/badge)](https://www.codefactor.io/repository/github/c-sharp-v/datamodel)
[![Mutation testing badge](https://img.shields.io/endpoint?style=flat&url=https%3A%2F%2Fbadge-api.stryker-mutator.io%2Fgithub.com%2FC-Sharp-V%2FDataModel%2Fmaster)](https://dashboard.stryker-mutator.io/reports/github.com/C-Sharp-V/DataModel/master)
[![NuGet](https://img.shields.io/nuget/v/C-Sharp-V.DataModel.svg)](https://www.nuget.org/packages/C-Sharp-V.DataModel)

C#V components (a documentation parser tool, an analyzer, a compiler, and more) share data and represent it internally as classes. To ensure that all components use the same data format, they import these classes from this package.

The package contains the `CSharpV.DataModel` assembly, with the classes of the data model and `DataModelJsonContext`, the source-generated context used to read and write the data model in JSON. Both use the `CSharpV.Models` namespace. The context is optional: reflection-based serialization produces the same JSON.
