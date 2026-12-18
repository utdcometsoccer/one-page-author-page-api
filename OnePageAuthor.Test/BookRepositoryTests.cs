using InkStainedWretch.OnePageAuthorAPI.Entities;
using InkStainedWretch.OnePageAuthorAPI.NoSQL;
using Microsoft.Azure.Cosmos;
using Moq;

namespace OnePageAuthor.Test;

public class BookRepositoryTests
{
    [Fact]
    public async Task DeleteByIdAndAuthorIdAsync_UsesAuthorIdAsPartitionKey()
    {
        var container = new Mock<IDataContainer>();
        var bookId = Guid.NewGuid();
        var authorId = Guid.NewGuid();
        container.Setup(data => data.DeleteItemAsync<Book>(
                bookId.ToString(),
                It.Is<PartitionKey>(partitionKey => partitionKey.Equals(new PartitionKey(authorId.ToString())))))
            .Returns(Task.CompletedTask);
        var repository = new BookRepository(container.Object);

        var deleted = await repository.DeleteByIdAndAuthorIdAsync(bookId, authorId);

        Assert.True(deleted);
        container.Verify(data => data.DeleteItemAsync<Book>(
            bookId.ToString(),
            It.Is<PartitionKey>(partitionKey => partitionKey.Equals(new PartitionKey(authorId.ToString())))), Times.Once);
    }
}
