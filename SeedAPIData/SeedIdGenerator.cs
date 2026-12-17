using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace SeedAPIData;

public static class SeedIdGenerator
{
    public static string CreateId(string entityType, params string[] identityParts)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(entityType);
        ArgumentNullException.ThrowIfNull(identityParts);

        var identity = JsonSerializer.Serialize(new[] { entityType }.Concat(identityParts));
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(identity));
        return $"seed-{Convert.ToHexString(hash).ToLowerInvariant()}";
    }
}
