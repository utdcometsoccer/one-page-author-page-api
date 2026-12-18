using InkStainedWretch.OnePageAuthorAPI.Entities;
using BookEntity = InkStainedWretch.OnePageAuthorAPI.Entities.Book;

namespace InkStainedWretch.OnePageAuthorAPI.API;

public sealed class AuthorAdminData
{
    public required Author Author { get; set; }
    public List<BookEntity> Books { get; set; } = [];
}
