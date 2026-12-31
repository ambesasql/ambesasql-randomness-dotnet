using System.Text.Json;
using AmbesaSql.Entities.Interfaces.SQL;
using AmbesaSql.Entities.Sql;
using Microsoft.Extensions.DependencyInjection;

namespace AmbesaSql.Randomness.DotNet.Tests;

public sealed class DotNetRandomGeneratorTests
{
    [Fact]
    public void UseDotNetRandomGenerator_registers_one_DotNetRandomGenerator_as_the_generator_of_the_engine()
    {
        ServiceCollection services = new ServiceCollection();
        services.AddAmbesaSql(options => options.UseMemoryStorage().UseDotNetRandomGenerator());
        using ServiceProvider provider = services.BuildServiceProvider();

        IAmbesaSqlRandomGenerator generator = provider.GetRequiredService<IAmbesaSqlRandomGenerator>();

        Assert.IsType<DotNetRandomGenerator>(generator);
        Assert.Same(generator, provider.GetRequiredService<IAmbesaSqlRandomGenerator>());
    }

    [Fact]
    public async Task RANDOM_and_the_uuid_functions_take_their_values_from_the_generator_of_dotnet()
    {
        ServiceCollection services = new ServiceCollection();
        services.AddAmbesaSql(options => options.UseMemoryStorage().UseDotNetRandomGenerator());
        await using ServiceProvider provider = services.BuildServiceProvider();
        await using AsyncServiceScope scope = provider.CreateAsyncScope();

        IReadOnlyList<SqlStatementResult> results = await scope.ServiceProvider.GetRequiredService<ISqlExecutor>().ExecuteAsync("""
            CREATE DATABASE Azar
            USE Azar
            SELECT RANDOM() AS numero, GEN_RANDOM_UUID() AS uuid, NEWID() AS otro, UUIDV7() AS ordenado
            """);

        Assert.All(results, result => Assert.True(result.Succeeded, $"{result.Statement}: {result.Message}"));
        JsonElement row = Assert.Single(JsonDocument.Parse(results[^1].RowsJson!).RootElement.EnumerateArray());
        Assert.InRange(row.GetProperty("numero").GetDouble(), 0d, Math.BitDecrement(1d));
        Assert.Equal(4, row.GetProperty("uuid").GetGuid().Version);
        Assert.Equal(4, row.GetProperty("otro").GetGuid().Version);
        Assert.Equal(7, row.GetProperty("ordenado").GetGuid().Version);
    }
}
