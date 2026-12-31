using AmbesaSql.Randomness.DotNet;

namespace Microsoft.Extensions.DependencyInjection;

public static class DotNetRandomGeneratorRegistration
{
    /// <summary>
    /// Takes the values of RANDOM(), GEN_RANDOM_UUID(), NEWID() and UUIDV7() from the cryptographic generator of .NET:
    /// <c>AddAmbesaSql(options => options.UseDotNetRandomGenerator())</c>.
    /// </summary>
    public static AmbesaSqlOptions UseDotNetRandomGenerator(this AmbesaSqlOptions options) => options.UseRandomGenerator<DotNetRandomGenerator>();
}
