using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace SeedAPIData;

public static class SeedDataJsonMerger
{
    private static readonly (string CosmosName, string SeedName)[] AuthorFields =
    [
        ("IsDefault", "isDefault"),
        ("AuthorName", "name"),
        ("WelcomeText", "welcome"),
        ("AboutText", "aboutMe"),
        ("HeadShotURL", "headshot"),
        ("CopyrightText", "copyright"),
        ("EmailAddress", "email")
    ];

    private static readonly (string CosmosName, string SeedName)[] BookFields =
    [
        ("Title", "title"),
        ("Description", "description"),
        ("URL", "url"),
        ("Cover", "cover"),
        ("IsFeaturedHeroBook", "isFeaturedHeroBook"),
        ("Subtitle", "subtitle"),
        ("CoverImageAlt", "coverImageAlt"),
        ("PrimaryCtaLabel", "primaryCtaLabel"),
        ("SecondaryCtaLabel", "secondaryCtaLabel"),
        ("SecondaryCtaUrl", "secondaryCtaUrl"),
        ("Formats", "formats")
    ];

    private static readonly (string CosmosName, string SeedName)[] ArticleFields =
    [
        ("Title", "title"),
        ("Date", "date"),
        ("Publication", "publication"),
        ("URL", "url")
    ];

    private static readonly (string CosmosName, string SeedName)[] SocialFields =
    [
        ("Name", "name"),
        ("URL", "url")
    ];

    public static void Merge(
        JsonObject seedData,
        IReadOnlyCollection<JsonElement> authors,
        IReadOnlyCollection<JsonElement> books,
        IReadOnlyCollection<JsonElement> articles,
        IReadOnlyCollection<JsonElement> socials)
    {
        var latestAuthor = GetLatest(authors);
        if (latestAuthor.HasValue)
            MergeFields(seedData, latestAuthor.Value, AuthorFields);

        MergeItems(seedData, "books", books, "book", BookFields);
        MergeItems(seedData, "articles", articles, "article", ArticleFields);
        MergeItems(seedData, "social", socials, "social", SocialFields);
    }

    private static void MergeItems(
        JsonObject seedData,
        string arrayName,
        IReadOnlyCollection<JsonElement> databaseItems,
        string entityType,
        IReadOnlyCollection<(string CosmosName, string SeedName)> fields)
    {
        if (databaseItems.Count == 0)
            return;

        var seedItems = seedData[arrayName] switch
        {
            null => new JsonArray(),
            JsonArray array => array,
            _ => throw new JsonException($"Seed property '{arrayName}' must be an array.")
        };
        seedData[arrayName] ??= seedItems;

        var seedItemsByIdentity = new Dictionary<string, List<JsonObject>>(StringComparer.Ordinal);
        for (var index = 0; index < seedItems.Count; index++)
        {
            if (seedItems[index] is not JsonObject item)
                continue;

            var identity = GetIdentity(item, entityType, index);
            if (!seedItemsByIdentity.TryGetValue(identity, out var matches))
            {
                matches = [];
                seedItemsByIdentity.Add(identity, matches);
            }

            matches.Add(item);
        }

        var latestDatabaseItems = databaseItems
            .Select(item => new { Item = item, Identity = GetIdentity(item, entityType) })
            .GroupBy(entry => entry.Identity, StringComparer.Ordinal)
            .Select(group => group
                .OrderByDescending(entry => GetTimestamp(entry.Item))
                .ThenBy(entry => entry.Item.GetRawText(), StringComparer.Ordinal)
                .First())
            .OrderBy(entry => entry.Identity, StringComparer.Ordinal);

        foreach (var entry in latestDatabaseItems)
        {
            if (seedItemsByIdentity.TryGetValue(entry.Identity, out var matchingItems))
            {
                foreach (var matchingItem in matchingItems)
                    MergeFields(matchingItem, entry.Item, fields);

                continue;
            }

            var newItem = new JsonObject();
            MergeFields(newItem, entry.Item, fields);
            seedItems.Add(newItem);
            seedItemsByIdentity[entry.Identity] = [newItem];
        }
    }

    private static void MergeFields(
        JsonObject target,
        JsonElement source,
        IReadOnlyCollection<(string CosmosName, string SeedName)> fields)
    {
        foreach (var (cosmosName, seedName) in fields)
        {
            if (source.TryGetProperty(cosmosName, out var value))
                target[seedName] = JsonNode.Parse(value.GetRawText());
        }
    }

    private static JsonElement? GetLatest(IEnumerable<JsonElement> items)
    {
        var orderedItems = items
            .OrderByDescending(GetTimestamp)
            .ThenBy(item => item.GetRawText(), StringComparer.Ordinal)
            .ToArray();

        return orderedItems.Length == 0 ? null : orderedItems[0];
    }

    private static long GetTimestamp(JsonElement item)
    {
        return item.TryGetProperty("_ts", out var timestamp) && timestamp.TryGetInt64(out var value)
            ? value
            : 0;
    }

    private static string GetIdentity(JsonObject item, string entityType, int position)
    {
        var url = GetString(item, "url").Trim();
        if (!string.IsNullOrWhiteSpace(url))
            return SeedIdGenerator.CreateId($"merge-{entityType}", "url", url);

        var title = GetString(item, "title").Trim();
        if (!string.IsNullOrWhiteSpace(title))
        {
            return entityType == "article"
                ? SeedIdGenerator.CreateId($"merge-{entityType}", "title-date", title, NormalizeDate(GetString(item, "date")))
                : SeedIdGenerator.CreateId($"merge-{entityType}", "title", title);
        }

        var name = GetString(item, "name").Trim();
        if (!string.IsNullOrWhiteSpace(name))
            return SeedIdGenerator.CreateId($"merge-{entityType}", "name", name);

        return SeedIdGenerator.CreateId($"merge-{entityType}", "position", position.ToString(CultureInfo.InvariantCulture));
    }

    private static string GetIdentity(JsonElement item, string entityType)
    {
        var url = GetString(item, "URL").Trim();
        if (!string.IsNullOrWhiteSpace(url))
            return SeedIdGenerator.CreateId($"merge-{entityType}", "url", url);

        var title = GetString(item, "Title").Trim();
        if (!string.IsNullOrWhiteSpace(title))
        {
            return entityType == "article"
                ? SeedIdGenerator.CreateId($"merge-{entityType}", "title-date", title, NormalizeDate(GetString(item, "Date")))
                : SeedIdGenerator.CreateId($"merge-{entityType}", "title", title);
        }

        var name = GetString(item, "Name").Trim();
        if (!string.IsNullOrWhiteSpace(name))
            return SeedIdGenerator.CreateId($"merge-{entityType}", "name", name);

        return SeedIdGenerator.CreateId($"merge-{entityType}", "id", GetString(item, "id"));
    }

    private static string GetString(JsonObject item, string propertyName)
    {
        return item[propertyName] is JsonValue value && value.TryGetValue<string>(out var result)
            ? result ?? string.Empty
            : string.Empty;
    }

    private static string GetString(JsonElement item, string propertyName)
    {
        return item.TryGetProperty(propertyName, out var property) && property.ValueKind == JsonValueKind.String
            ? property.GetString() ?? string.Empty
            : string.Empty;
    }

    private static string NormalizeDate(string value)
    {
        return DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var date)
            ? date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            : value.Trim();
    }
}
