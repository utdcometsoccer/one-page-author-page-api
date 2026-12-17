using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Azure.Cosmos;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace SeedAPIData;

public static class CosmosSeedDataMerger
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public static async Task MergeIntoSeedFilesAsync(
        string dataRoot,
        IEnumerable<string> files,
        Database database)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dataRoot);
        ArgumentNullException.ThrowIfNull(files);
        ArgumentNullException.ThrowIfNull(database);

        var authorsContainer = database.GetContainer("Authors");
        var booksContainer = database.GetContainer("Books");
        var articlesContainer = database.GetContainer("Articles");
        var socialsContainer = database.GetContainer("Socials");

        foreach (var file in files)
        {
            var sourceIdentity = GetSourceIdentity(dataRoot, file);
            var authorDocuments = await ReadDocumentsAsync(
                authorsContainer,
                new QueryDefinition(
                    "SELECT * FROM c WHERE c.TopLevelDomain = @topLevelDomain AND c.SecondLevelDomain = @secondLevelDomain AND c.LanguageName = @languageName AND c.RegionName = @regionName")
                    .WithParameter("@topLevelDomain", sourceIdentity.TopLevelDomain)
                    .WithParameter("@secondLevelDomain", sourceIdentity.SecondLevelDomain)
                    .WithParameter("@languageName", sourceIdentity.LanguageName)
                    .WithParameter("@regionName", sourceIdentity.RegionName));

            if (authorDocuments.Count == 0)
            {
                Console.WriteLine($"No Cosmos author matched {Path.GetRelativePath(dataRoot, file)}; left the seed file unchanged.");
                continue;
            }

            var books = new List<JsonElement>();
            var articles = new List<JsonElement>();
            var socials = new List<JsonElement>();
            var authorIds = authorDocuments
                .Select(document => GetString(document, "id"))
                .Where(id => !string.IsNullOrWhiteSpace(id))
                .Distinct(StringComparer.Ordinal);

            foreach (var authorId in authorIds)
            {
                var requestOptions = new QueryRequestOptions { PartitionKey = new PartitionKey(authorId) };
                var authorQuery = new QueryDefinition("SELECT * FROM c WHERE c.AuthorID = @authorId")
                    .WithParameter("@authorId", authorId);
                var relatedDocuments = await Task.WhenAll(
                    ReadDocumentsAsync(booksContainer, authorQuery, requestOptions),
                    ReadDocumentsAsync(articlesContainer, authorQuery, requestOptions),
                    ReadDocumentsAsync(socialsContainer, authorQuery, requestOptions));

                books.AddRange(relatedDocuments[0]);
                articles.AddRange(relatedDocuments[1]);
                socials.AddRange(relatedDocuments[2]);
            }

            var seedData = JsonNode.Parse(await File.ReadAllTextAsync(file)) as JsonObject
                ?? throw new System.Text.Json.JsonException($"Seed file '{file}' must contain a JSON object.");

            var originalData = seedData.ToJsonString(JsonOptions);
            SeedDataJsonMerger.Merge(seedData, authorDocuments, books, articles, socials);
            var output = seedData.ToJsonString(JsonOptions);
            if (!string.Equals(originalData, output, StringComparison.Ordinal))
            {
                await File.WriteAllTextAsync(file, output + Environment.NewLine);
                Console.WriteLine($"Merged Cosmos data into {Path.GetRelativePath(dataRoot, file)}.");
            }
            else
            {
                Console.WriteLine($"No changes needed for {Path.GetRelativePath(dataRoot, file)}.");
            }

        }
    }

    private static async Task<List<JsonElement>> ReadDocumentsAsync(
        Container container,
        QueryDefinition query,
        QueryRequestOptions? requestOptions = null)
    {
        var documents = new List<JsonElement>();
        using var iterator = container.GetItemQueryIterator<JObject>(query, requestOptions: requestOptions);

        while (iterator.HasMoreResults)
        {
            var response = await iterator.ReadNextAsync();
            foreach (var document in response.Resource)
            {
                using var parsed = JsonDocument.Parse(document.ToString(Formatting.None));
                documents.Add(parsed.RootElement.Clone());
            }
        }

        return documents;
    }

    private static SourceIdentity GetSourceIdentity(string dataRoot, string file)
    {
        var relativeParts = Path.GetRelativePath(dataRoot, file)
            .Split([Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar], StringSplitOptions.RemoveEmptyEntries);
        if (relativeParts.Length < 3)
            throw new InvalidDataException($"Seed file '{file}' must be under a domain folder.");

        const string prefix = "author-data-";
        var fileName = Path.GetFileNameWithoutExtension(file);
        if (!fileName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException($"Seed file '{file}' must use the '{prefix}<language>-<region>.json' naming convention.");

        var locale = fileName[prefix.Length..].Split('-', StringSplitOptions.RemoveEmptyEntries);
        if (locale.Length != 2)
            throw new InvalidDataException($"Seed file '{file}' must include a language and region.");

        return new SourceIdentity(
            relativeParts[0],
            relativeParts[1],
            locale[0],
            locale[1]);
    }

    private static string GetString(JsonElement document, string propertyName)
    {
        return document.TryGetProperty(propertyName, out var property) && property.ValueKind == JsonValueKind.String
            ? property.GetString() ?? string.Empty
            : string.Empty;
    }

    private sealed record SourceIdentity(
        string TopLevelDomain,
        string SecondLevelDomain,
        string LanguageName,
        string RegionName);
}
