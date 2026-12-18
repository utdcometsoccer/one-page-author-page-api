using System.Text.Json;
using SeedAPIData;

namespace OnePageAuthor.Test;

public class BookJsonMapperTests
{
    [Fact]
    public void Map_AllJsonFields_PopulatesBook()
    {
        const string json = """
            {
              "title": "Featured Title",
              "description": "Featured description",
              "url": "https://example.com/book",
              "cover": "/covers/book.jpg",
              "isFeaturedHeroBook": true,
              "subtitle": "Featured subtitle",
              "coverImageAlt": "Featured cover",
              "primaryCtaLabel": "Buy Now",
              "secondaryCtaLabel": "Learn More",
              "secondaryCtaUrl": "https://example.com/details",
              "formats": ["Hardcover", "eBook"]
            }
            """;
        using var document = JsonDocument.Parse(json);
        using var updatedDocument = JsonDocument.Parse("""
            {
              "title": "Updated Featured Title",
              "url": "https://example.com/book",
              "description": "Updated description"
            }
            """);

        var book = BookJsonMapper.Map(document.RootElement, "author-123");
        var updatedBook = BookJsonMapper.Map(updatedDocument.RootElement, "author-123");

        Assert.False(string.IsNullOrWhiteSpace(book.id));
        Assert.Equal(book.id, updatedBook.id);
        Assert.Equal("author-123", book.AuthorID);
        Assert.Equal("Featured Title", book.Title);
        Assert.Equal("Featured description", book.Description);
        Assert.Equal("https://example.com/book", book.URL.ToString());
        Assert.Equal("/covers/book.jpg", book.Cover.ToString());
        Assert.True(book.IsFeaturedHeroBook);
        Assert.Equal("Featured subtitle", book.Subtitle);
        Assert.Equal("Featured cover", book.CoverImageAlt);
        Assert.Equal("Buy Now", book.PrimaryCtaLabel);
        Assert.Equal("Learn More", book.SecondaryCtaLabel);
        Assert.Equal("https://example.com/details", book.SecondaryCtaUrl);
        Assert.Equal(new[] { "Hardcover", "eBook" }, book.Formats);
    }

    [Fact]
    public void Map_MissingOptionalFields_UsesDefaults()
    {
        const string json = """
            {
              "title": "Basic Title",
              "description": "Basic description"
            }
            """;
        using var document = JsonDocument.Parse(json);

        var book = BookJsonMapper.Map(document.RootElement, "author-123");

        Assert.False(string.IsNullOrWhiteSpace(book.id));
        Assert.Equal("author-123", book.AuthorID);
        Assert.False(book.IsFeaturedHeroBook);
        Assert.Null(book.Subtitle);
        Assert.Null(book.CoverImageAlt);
        Assert.Null(book.PrimaryCtaLabel);
        Assert.Null(book.SecondaryCtaLabel);
        Assert.Null(book.SecondaryCtaUrl);
        Assert.Empty(book.Formats);
        Assert.Equal("https://example.com/", book.URL.ToString());
        Assert.Equal("https://example.com/cover.jpg", book.Cover.ToString());
    }
}
