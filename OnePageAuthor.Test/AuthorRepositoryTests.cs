using Microsoft.Azure.Cosmos;
using Moq;
using InkStainedWretch.OnePageAuthorAPI.NoSQL;
using InkStainedWretch.OnePageAuthorAPI.Entities;

namespace OnePageAuthor.Test
{
    public class AuthorRepositoryTests
    {
        [Fact]
        public void ThrowsOnNullArguments()
        {
            Assert.Throws<ArgumentNullException>(() => new AuthorRepository((IDataContainer)null!));
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsAuthor()
        {
            var cosmosMock = new Mock<IDataContainer>();
            var authorId = Guid.NewGuid();
            var author = new Author
            {
                id = authorId.ToString(),
                AuthorName = "Test Author",
                TopLevelDomain = "com",
                SecondLevelDomain = "example",
                LanguageName = "en",
                RegionName = "us",
                WelcomeText = "Welcome!",
                AboutText = "About me.",
                CopyrightText = "Copyright",
                EmailAddress = "test@example.com"
            };
            var iteratorMock = new Mock<FeedIterator<Author>>();
            var responseMock = new Mock<FeedResponse<Author>>();
            responseMock.Setup(r => r.Resource).Returns(new List<Author> { author });
            iteratorMock.SetupSequence(i => i.HasMoreResults).Returns(true).Returns(false);
            iteratorMock.Setup(i => i.ReadNextAsync(It.IsAny<CancellationToken>())).ReturnsAsync(responseMock.Object);
            cosmosMock.Setup(c => c.GetItemQueryIterator<Author>(It.IsAny<QueryDefinition>(), null, null)).Returns(iteratorMock.Object);
            var repo = new AuthorRepository(cosmosMock.Object);
            var result = await repo.GetByIdAsync(authorId);
            cosmosMock.Verify(c => c.GetItemQueryIterator<Author>(It.IsAny<QueryDefinition>(), null, null), Times.Once);
            Assert.NotNull(result);
            Assert.Equal(author.AuthorName, result.AuthorName);
        }

        [Fact]
        public async Task GetByDomainAndLocaleAsync_ReturnsAuthors()
        {
            var cosmosMock = new Mock<IDataContainer>();
            var authors = new List<Author> {
                new Author {
                    id = Guid.NewGuid().ToString(),
                    AuthorName = "A1",
                    TopLevelDomain = "com",
                    SecondLevelDomain = "example",
                    LanguageName = "en",
                    RegionName = "us",
                    WelcomeText = "Welcome!",
                    AboutText = "About me.",
                    CopyrightText = "Copyright",
                    EmailAddress = "a1@example.com"
                },
                new Author {
                    id = Guid.NewGuid().ToString(),
                    AuthorName = "A2",
                    TopLevelDomain = "com",
                    SecondLevelDomain = "example",
                    LanguageName = "en",
                    RegionName = "us",
                    WelcomeText = "Welcome!",
                    AboutText = "About me.",
                    CopyrightText = "Copyright",
                    EmailAddress = "a2@example.com"
                }
            };
            var iteratorMock = new Mock<FeedIterator<Author>>();
            var firstResponseMock = new Mock<FeedResponse<Author>>();
            firstResponseMock.Setup(r => r.Resource).Returns(new List<Author> { authors[0] });
            var secondResponseMock = new Mock<FeedResponse<Author>>();
            secondResponseMock.Setup(r => r.Resource).Returns(new List<Author> { authors[1] });
            iteratorMock.SetupSequence(i => i.HasMoreResults)
                .Returns(true)
                .Returns(true)
                .Returns(false);
            iteratorMock.SetupSequence(i => i.ReadNextAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(firstResponseMock.Object)
                .ReturnsAsync(secondResponseMock.Object);
            cosmosMock.Setup(c => c.GetItemQueryIterator<Author>(It.IsAny<QueryDefinition>(), null, null)).Returns(iteratorMock.Object);
            var repo = new AuthorRepository(cosmosMock.Object);
            var result = await repo.GetByDomainAndLocaleAsync("tld", "sld", "en", "us");
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task GetByDomainAndDefaultAsync_ReturnsAuthors()
        {
            var cosmosMock = new Mock<IDataContainer>();
            var authors = new List<Author> {
                new Author {
                    id = Guid.NewGuid().ToString(),
                    AuthorName = "A1",
                    TopLevelDomain = "com",
                    SecondLevelDomain = "example",
                    LanguageName = "en",
                    RegionName = "us",
                    WelcomeText = "Welcome!",
                    AboutText = "About me.",
                    CopyrightText = "Copyright",
                    EmailAddress = "a1@example.com",
                    IsDefault = true
                },
                new Author {
                    id = Guid.NewGuid().ToString(),
                    AuthorName = "A2",
                    TopLevelDomain = "com",
                    SecondLevelDomain = "example",
                    LanguageName = "en",
                    RegionName = "us",
                    WelcomeText = "Welcome!",
                    AboutText = "About me.",
                    CopyrightText = "Copyright",
                    EmailAddress = "a2@example.com"
                }
            };
            var iteratorMock = new Mock<FeedIterator<Author>>();
            var responseMock = new Mock<FeedResponse<Author>>();
            responseMock.Setup(r => r.Resource).Returns(authors);
            iteratorMock.SetupSequence(i => i.HasMoreResults)
                .Returns(true)
                .Returns(false);
            iteratorMock.Setup(i => i.ReadNextAsync(It.IsAny<CancellationToken>())).ReturnsAsync(responseMock.Object);
            cosmosMock.Setup(c => c.GetItemQueryIterator<Author>(It.IsAny<QueryDefinition>(), null, null)).Returns(iteratorMock.Object);
            var repo = new AuthorRepository(cosmosMock.Object);
            var result = await repo.GetByDomainAndDefaultAsync("tld", "sld");
            Assert.NotNull(result);
            Assert.Contains(result, a => a.IsDefault);
        }

        [Fact]
        public async Task GetByDomainAsync_ReturnsAuthors()
        {
            var cosmosMock = new Mock<IDataContainer>();
            var authors = new List<Author> {
                new Author {
                    id = Guid.NewGuid().ToString(),
                    AuthorName = "A1",
                    TopLevelDomain = "com",
                    SecondLevelDomain = "example",
                    LanguageName = "en",
                    RegionName = "us",
                    WelcomeText = "Welcome!",
                    AboutText = "About me.",
                    CopyrightText = "Copyright",
                    EmailAddress = "a1@example.com"
                },
                new Author {
                    id = Guid.NewGuid().ToString(),
                    AuthorName = "A2",
                    TopLevelDomain = "com",
                    SecondLevelDomain = "example",
                    LanguageName = "en",
                    RegionName = "us",
                    WelcomeText = "Welcome!",
                    AboutText = "About me.",
                    CopyrightText = "Copyright",
                    EmailAddress = "a2@example.com"
                }
            };
            var iteratorMock = new Mock<FeedIterator<Author>>();
            var responseMock = new Mock<FeedResponse<Author>>();
            responseMock.Setup(r => r.Resource).Returns(authors);
            iteratorMock.SetupSequence(i => i.HasMoreResults)
                .Returns(true)
                .Returns(false);
            iteratorMock.Setup(i => i.ReadNextAsync(It.IsAny<CancellationToken>())).ReturnsAsync(responseMock.Object);
            cosmosMock.Setup(c => c.GetItemQueryIterator<Author>(It.IsAny<QueryDefinition>(), null, null)).Returns(iteratorMock.Object);
            var repo = new AuthorRepository(cosmosMock.Object);
            var result = await repo.GetByDomainAsync("tld", "sld");
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task GetByEmailAsync_ReturnsAuthors()
        {
            var cosmosMock = new Mock<IDataContainer>();
            var authors = new List<Author> {
                new Author {
                    id = Guid.NewGuid().ToString(),
                    AuthorName = "A1",
                    TopLevelDomain = "com",
                    SecondLevelDomain = "example",
                    LanguageName = "en",
                    RegionName = "us",
                    WelcomeText = "Welcome!",
                    AboutText = "About me.",
                    CopyrightText = "Copyright",
                    EmailAddress = "author@example.com"
                }
            };
            var iteratorMock = new Mock<FeedIterator<Author>>();
            var responseMock = new Mock<FeedResponse<Author>>();
            responseMock.Setup(r => r.Resource).Returns(authors);
            iteratorMock.SetupSequence(i => i.HasMoreResults)
                .Returns(true)
                .Returns(false);
            iteratorMock.Setup(i => i.ReadNextAsync(It.IsAny<CancellationToken>())).ReturnsAsync(responseMock.Object);
            cosmosMock.Setup(c => c.GetItemQueryIterator<Author>(It.IsAny<QueryDefinition>(), null, null)).Returns(iteratorMock.Object);
            var repo = new AuthorRepository(cosmosMock.Object);
            var result = await repo.GetByEmailAsync("author@example.com");
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal("author@example.com", result[0].EmailAddress);
        }

        [Fact]
        public async Task GetAllPagedAsync_ReturnsPagedAuthors()
        {
            var cosmosMock = new Mock<IDataContainer>();
            var authors = new List<Author> {
                new Author {
                    id = Guid.NewGuid().ToString(),
                    AuthorName = "Alice",
                    TopLevelDomain = "com",
                    SecondLevelDomain = "alice",
                    LanguageName = "en",
                    RegionName = "us",
                    WelcomeText = "Welcome!",
                    AboutText = "About Alice.",
                    CopyrightText = "Copyright",
                    EmailAddress = "alice@example.com"
                },
                new Author {
                    id = Guid.NewGuid().ToString(),
                    AuthorName = "Bob",
                    TopLevelDomain = "com",
                    SecondLevelDomain = "bob",
                    LanguageName = "en",
                    RegionName = "us",
                    WelcomeText = "Welcome!",
                    AboutText = "About Bob.",
                    CopyrightText = "Copyright",
                    EmailAddress = "bob@example.com"
                }
            };
            QueryDefinition? capturedQuery = null;
            var iteratorMock = new Mock<FeedIterator<Author>>();
            var responseMock = new Mock<FeedResponse<Author>>();
            responseMock.Setup(r => r.Resource).Returns(authors);
            iteratorMock.SetupSequence(i => i.HasMoreResults)
                .Returns(true)
                .Returns(false);
            iteratorMock.Setup(i => i.ReadNextAsync(It.IsAny<CancellationToken>())).ReturnsAsync(responseMock.Object);
            cosmosMock
                .Setup(c => c.GetItemQueryIterator<Author>(It.IsAny<QueryDefinition>(), null, null))
                .Callback<QueryDefinition, string?, QueryRequestOptions?>((q, _, __) => capturedQuery = q)
                .Returns(iteratorMock.Object);
            var repo = new AuthorRepository(cosmosMock.Object);
            var result = await repo.GetAllPagedAsync(1, 10);
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.Equal(new[] { authors[0].id, authors[1].id }, result.Select(author => author.id));
            cosmosMock.Verify(c => c.GetItemQueryIterator<Author>(It.IsAny<QueryDefinition>(), null, null), Times.Once);
            Assert.NotNull(capturedQuery);
            Assert.Contains("ORDER BY c.AuthorName, c.id", capturedQuery.QueryText);
        }

        [Fact]
        public async Task UpdateByDocumentIdAsync_UsesEmailPartitionKey()
        {
            var container = new Mock<IDataContainer>();
            var authorId = Guid.NewGuid();
            var existing = CreateAuthor(authorId, "author@example.com");
            var updated = CreateAuthor(authorId, "author@example.com");
            updated.AuthorName = "Updated author";
            SetupAuthorQuery(container, existing);
            container.Setup(data => data.ReplaceItemAsync(
                    updated,
                    updated.id,
                    It.Is<PartitionKey>(key => key.Equals(new PartitionKey(existing.EmailAddress)))))
                .ReturnsAsync(Mock.Of<ItemResponse<Author>>());
            var repository = new AuthorRepository(container.Object);

            var result = await repository.UpdateByDocumentIdAsync(updated);

            Assert.Same(updated, result);
            container.Verify(data => data.ReplaceItemAsync(
                updated,
                updated.id,
                It.Is<PartitionKey>(key => key.Equals(new PartitionKey(existing.EmailAddress)))), Times.Once);
        }

        [Fact]
        public async Task UpdateByDocumentIdAsync_EmailChanges_MovesPartitionAndRemovesOldCopy()
        {
            var container = new Mock<IDataContainer>();
            var authorId = Guid.NewGuid();
            var existing = CreateAuthor(authorId, "old@example.com");
            var updated = CreateAuthor(authorId, "new@example.com");
            SetupAuthorQuery(container, existing);
            container.Setup(data => data.CreateItemAsync(
                    updated,
                    It.Is<PartitionKey>(key => key.Equals(new PartitionKey(updated.EmailAddress)))))
                .ReturnsAsync(Mock.Of<ItemResponse<Author>>());
            container.Setup(data => data.DeleteItemAsync<Author>(
                    existing.id,
                    It.Is<PartitionKey>(key => key.Equals(new PartitionKey(existing.EmailAddress)))))
                .Returns(Task.CompletedTask);
            var repository = new AuthorRepository(container.Object);

            await repository.UpdateByDocumentIdAsync(updated);

            container.Verify(data => data.CreateItemAsync(
                updated,
                It.Is<PartitionKey>(key => key.Equals(new PartitionKey(updated.EmailAddress)))), Times.Once);
            container.Verify(data => data.DeleteItemAsync<Author>(
                existing.id,
                It.Is<PartitionKey>(key => key.Equals(new PartitionKey(existing.EmailAddress)))), Times.Once);
        }

        private static Author CreateAuthor(Guid id, string email) => new()
        {
            id = id.ToString(),
            TopLevelDomain = "com",
            SecondLevelDomain = "example",
            LanguageName = "en",
            RegionName = "US",
            AuthorName = "Author",
            WelcomeText = string.Empty,
            AboutText = string.Empty,
            CopyrightText = string.Empty,
            EmailAddress = email
        };

        private static void SetupAuthorQuery(Mock<IDataContainer> container, Author author)
        {
            var iterator = new Mock<FeedIterator<Author>>();
            var response = new Mock<FeedResponse<Author>>();
            response.Setup(value => value.Resource).Returns(new List<Author> { author });
            iterator.SetupSequence(value => value.HasMoreResults).Returns(true).Returns(false);
            iterator.Setup(value => value.ReadNextAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(response.Object);
            container.Setup(value => value.GetItemQueryIterator<Author>(
                    It.IsAny<QueryDefinition>(), null, null))
                .Returns(iterator.Object);
        }
    }
}
