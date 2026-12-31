using AmbesaSql.Randomness.ContractTests;

namespace AmbesaSql.Randomness.DotNet.Tests;

public sealed class DotNetRandomGeneratorContractTests : RandomGeneratorContractTests
{
    private readonly DotNetRandomGenerator DotNetRandomGenerator = new DotNetRandomGenerator();

    protected override IAmbesaSqlRandomGenerator Generator => DotNetRandomGenerator;
}
