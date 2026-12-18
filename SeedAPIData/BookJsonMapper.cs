using System.Text.Json;
using InkStainedWretch.OnePageAuthorAPI.Entities;

namespace SeedAPIData;

public static class BookJsonMapper
{
    public static Book Map(JsonElement bookElement, string authorId, int position = 0)
    {
        var title = GetString(bookElement, "title");
        var sourceUrl = GetString(bookElement, "url").Trim();
        var url = GetUri(bookElement, "url", UriKind.Absolute, "https://example.com");
        var cover = GetUri(bookElement, "cover", UriKind.RelativeOrAbsolute, "https://example.com/cover.jpg");
        var identityParts = !string.IsNullOrWhiteSpace(sourceUrl)
            ? new[] { "url", sourceUrl }
            : !string.IsNullOrWhiteSpace(title)
                ? new[] { "title", title.Trim() }
                : new[] { "position", position.ToString() };

        var formats = new List<string>();
        if (bookElement.TryGetProperty("formats", out var formatsElement) &&
            formatsElement.ValueKind == JsonValueKind.Array)
        {
            foreach (var format in formatsElement.EnumerateArray())
            {
                if (format.ValueKind == JsonValueKind.String)
                {
                    var value = format.GetString();
                    if (!string.IsNullOrWhiteSpace(value))
                        formats.Add(value);
                }
            }
        }

        return new Book
        {
            id = SeedIdGenerator.CreateId("book", new[] { authorId }.Concat(identityParts).ToArray()),
            AuthorID = authorId,
            Title = title,
            Description = GetString(bookElement, "description"),
            URL = url,
            Cover = cover,
            IsFeaturedHeroBook = GetBoolean(bookElement, "isFeaturedHeroBook"),
            Subtitle = GetNullableString(bookElement, "subtitle"),
            CoverImageAlt = GetNullableString(bookElement, "coverImageAlt"),
            PrimaryCtaLabel = GetNullableString(bookElement, "primaryCtaLabel"),
            SecondaryCtaLabel = GetNullableString(bookElement, "secondaryCtaLabel"),
            SecondaryCtaUrl = GetNullableString(bookElement, "secondaryCtaUrl"),
            Formats = formats
        };
    }

    private static string GetString(JsonElement element, string propertyName)
    {
        return element.TryGetProperty(propertyName, out var property) &&
               property.ValueKind == JsonValueKind.String
            ? property.GetString() ?? string.Empty
            : string.Empty;
    }

    private static string? GetNullableString(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var property) ||
            property.ValueKind != JsonValueKind.String)
            return null;

        return string.IsNullOrWhiteSpace(property.GetString()) ? null : property.GetString();
    }

    private static bool GetBoolean(JsonElement element, string propertyName)
    {
        return element.TryGetProperty(propertyName, out var property) &&
               property.ValueKind == JsonValueKind.True;
    }

    private static Uri GetUri(
        JsonElement element,
        string propertyName,
        UriKind uriKind,
        string fallback)
    {
        return element.TryGetProperty(propertyName, out var property) &&
               property.ValueKind == JsonValueKind.String &&
               Uri.TryCreate(property.GetString(), uriKind, out var uri)
            ? uri
            : new Uri(fallback);
    }
}
