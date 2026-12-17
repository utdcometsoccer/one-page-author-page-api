using System.Text.Json;
using System.Text.Json.Nodes;
using SeedAPIData;

namespace OnePageAuthor.Test;

public class SeedDataJsonMergerTests
{
    [Fact]
    public void Merge_CosmosWinsAndAddsRecords_WithoutDuplicatingOnRepeat()
    {
        var seedData = JsonNode.Parse(
            """
            {
              "name": "Seed Author",
              "email": "seed@example.com",
              "books": [
                {
                  "title": "Seed Book",
                  "description": "Seed description",
                  "url": "https://example.com/book",
                  "primaryCtaLabel": "Buy now",
                  "seedOnlyField": "preserve"
                }
              ],
              "articles": [],
              "social": []
            }
            """)!.AsObject();
        using var author = JsonDocument.Parse(
            """{"AuthorName":"Database Author","WelcomeText":"Database welcome","IsDefault":true,"_ts":10}""");
        using var olderBook = JsonDocument.Parse(
            """{"Title":"Older title","Description":"Older description","URL":"https://example.com/book","_ts":10}""");
        using var latestBook = JsonDocument.Parse(
            """{"Title":"Current title","Description":"Current description","URL":"https://example.com/book","IsFeaturedHeroBook":true,"_ts":20}""");
        using var newBook = JsonDocument.Parse(
            """{"Title":"Database-only book","Description":"Another book","URL":"https://example.com/new-book","_ts":15}""");
        using var article = JsonDocument.Parse(
            """{"Title":"Database article","Date":"2026-01-02T00:00:00","Publication":"Example","URL":"https://example.com/article","_ts":12}""");
        using var social = JsonDocument.Parse(
            """{"Name":"Mastodon","URL":"https://example.social/@author","_ts":12}""");

        var databaseAuthors = new[] { author.RootElement };
        var databaseBooks = new[] { olderBook.RootElement, latestBook.RootElement, newBook.RootElement };
        var databaseArticles = new[] { article.RootElement };
        var databaseSocials = new[] { social.RootElement };

        SeedDataJsonMerger.Merge(seedData, databaseAuthors, databaseBooks, databaseArticles, databaseSocials);
        SeedDataJsonMerger.Merge(seedData, databaseAuthors, databaseBooks, databaseArticles, databaseSocials);

        Assert.Equal("Database Author", seedData["name"]!.GetValue<string>());
        Assert.True(seedData["isDefault"]!.GetValue<bool>());
        Assert.Equal("seed@example.com", seedData["email"]!.GetValue<string>());

        var books = seedData["books"]!.AsArray();
        Assert.Equal(2, books.Count);
        Assert.Equal("Current title", books[0]!["title"]!.GetValue<string>());
        Assert.Equal("Current description", books[0]!["description"]!.GetValue<string>());
        Assert.True(books[0]!["isFeaturedHeroBook"]!.GetValue<bool>());
        Assert.Equal("Buy now", books[0]!["primaryCtaLabel"]!.GetValue<string>());
        Assert.Equal("preserve", books[0]!["seedOnlyField"]!.GetValue<string>());
        Assert.Equal("Database-only book", books[1]!["title"]!.GetValue<string>());
        Assert.Single(seedData["articles"]!.AsArray());
        Assert.Equal("Database article", seedData["articles"]![0]!["title"]!.GetValue<string>());
        Assert.Single(seedData["social"]!.AsArray());
        Assert.Equal("Mastodon", seedData["social"]![0]!["name"]!.GetValue<string>());
    }
}
