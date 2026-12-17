using InkStainedWretch.OnePageAuthorAPI.API;
using Microsoft.Azure.Cosmos;
using BookEntity = InkStainedWretch.OnePageAuthorAPI.Entities.Book;

namespace InkStainedWretch.OnePageAuthorAPI.NoSQL;

public sealed class BookRepository : GenericRepository<BookEntity>, IBookRepository
{
    public BookRepository(Container container) : base(container)
    {
    }

    public BookRepository(IDataContainer container) : base(container)
    {
    }

    public override async Task<BookEntity?> GetByIdAsync(Guid id)
    {
        var query = new QueryDefinition("SELECT * FROM c WHERE c.id = @id")
            .WithParameter("@id", id.ToString());
        using var iterator = _container.GetItemQueryIterator<BookEntity>(query);
        while (iterator.HasMoreResults)
        {
            var response = await iterator.ReadNextAsync();
            var book = response.Resource.FirstOrDefault();
            if (book != null)
                return book;
        }

        return null;
    }

    public override async Task<BookEntity> UpdateAsync(BookEntity book)
    {
        var response = await _container.ReplaceItemAsync(
            book,
            book.id,
            new PartitionKey(book.AuthorID));
        return response.Resource;
    }

    public override async Task<bool> DeleteAsync(Guid id)
    {
        var book = await GetByIdAsync(id);
        return book != null
            && await DeleteByIdAndAuthorIdAsync(id, Guid.Parse(book.AuthorID));
    }

    public async Task<bool> DeleteByIdAndAuthorIdAsync(Guid bookId, Guid authorId)
    {
        try
        {
            await _container.DeleteItemAsync<BookEntity>(
                bookId.ToString(),
                new PartitionKey(authorId.ToString()));
            return true;
        }
        catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return false;
        }
    }
}
