# AmbesaSql.Randomness.DotNet

The random values of .NET for [AmbesaSQL®](https://ambesasql.com), the SQL database that returns complete objects as nested JSON: where the engine embedded in an application takes the values of `RANDOM()`, `GEN_RANDOM_UUID()`, `NEWID()` and `UUIDV7()`.

- The numbers come from the cryptographic generator of .NET, without a seed.
- It works everywhere, the browser included.

## You may not need it alone

`AmbesaSql.Disk`, `AmbesaSql.Memory` and `AmbesaSql.Browser` bring the engine with this generator, the storage and the cryptography already chosen:

```
dotnet add package AmbesaSql.Disk
```

Use this package to choose each piece yourself:

```
dotnet add package AmbesaSql.Storage.Disk
dotnet add package AmbesaSql.Cryptography.DotNet
dotnet add package AmbesaSql.Randomness.DotNet
```

```csharp
builder.Services.AddAmbesaSql(options => options
    .UseDiskStorage()
    .UseDotNetCryptography()
    .UseDotNetRandomGenerator());
```

It needs .NET 11.

## License

Its use is governed by the `EULA.txt` of the package. The source is visible in the [repository](https://github.com/ambesasql/ambesasql-randomness-dotnet), under its own license.

© Sergi Ortiz Gómez. AmbesaSQL® is a registered trademark.
