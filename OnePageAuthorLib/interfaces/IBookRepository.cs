using BookEntity = InkStainedWretch.OnePageAuthorAPI.Entities.Book;

namespace InkStainedWretch.OnePageAuthorAPI.API;

public interface IBookRepository : IGenericRepository<BookEntity>
{
    Task<bool> DeleteByIdAndAuthorIdAsync(Guid bookId, Guid authorId);
}
