# AmbesaSQL® random values of .NET

The random values of the engine from .NET: `options.UseDotNetRandomGenerator()`.

| Project | How you get it |
|---|---|
| `AmbesaSql.Randomness.DotNet` | NuGet: `AmbesaSql.Randomness.DotNet` |

Its tests are in the same solution: `AmbesaSql.Randomness.DotNet.Tests`, which also runs the contract tests of `ambesasql-abstractions` (cloned next to this one). They test the project of this repository, not its package: `dotnet test`.

## Building

```
dotnet build
```

It needs the .NET 11 SDK and the engine (`AmbesaSql`), as a NuGet package. The engine is not on nuget.org yet: until it is, this repository can be read but not built.

## License

The source is visible, not free: you may read it, not use, change or redistribute it. See [LICENSE.md](LICENSE.md). What is compiled from it is used under the EULA ([EULA.txt](EULA.txt)).

© Sergi Ortiz Gómez. AmbesaSQL® is a registered trademark.