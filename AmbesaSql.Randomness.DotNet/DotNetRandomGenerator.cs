using System.Security.Cryptography;
using AmbesaSql.Entities.Interfaces.Randomness;

namespace AmbesaSql.Randomness.DotNet;

/// <summary>The values of RANDOM() and the UUID functions with .NET, from a cryptographic generator and without a seed.</summary>
public sealed class DotNetRandomGenerator : IAmbesaSqlRandomGenerator
{
    private const int SIGNIFICAND_BITS = 53;

    public double NextNumber()
    {
        Span<byte> randomBytes = stackalloc byte[sizeof(ulong)];
        RandomNumberGenerator.Fill(randomBytes);
        ulong significand = BitConverter.ToUInt64(randomBytes) >> (sizeof(ulong) * 8 - SIGNIFICAND_BITS);
        return significand / (double)(1UL << SIGNIFICAND_BITS);
    }

    public Guid NewUuid() => Guid.NewGuid();

    public Guid NewUuidVersion7() => Guid.CreateVersion7();
}
