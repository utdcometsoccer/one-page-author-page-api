using InkStainedWretch.OnePageAuthorAPI.Entities;

namespace InkStainedWretch.OnePageAuthorAPI.API
{
    /// <summary>
    /// Interface for AuthorRepository, supports querying by domain and locale properties.
    /// </summary>
    public interface IAuthorRepository : IGenericRepository<Author>
    {
        /// <summary>
        /// Gets an author by its document ID without assuming that ID is the partition key.
        /// </summary>
        Task<Author?> GetByDocumentIdAsync(Guid id);

        /// <summary>
        /// Replaces an author and moves the document if its email partition key changed.
        /// </summary>
        Task<Author> UpdateByDocumentIdAsync(Author author);

        /// <summary>
        /// Gets authors by TopLevelDomain and SecondLevelDomain where IsDefault is true.
        /// </summary>
        /// <param name="topLevelDomain">Top-level domain (e.g., "com").</param>
        /// <param name="secondLevelDomain">Second-level domain (e.g., "example").</param>
        /// <returns>List of matching Author entities with IsDefault true.</returns>
        Task<IList<Author>> GetByDomainAndDefaultAsync(string topLevelDomain, string secondLevelDomain);

        /// <summary>
        /// Gets authors by TopLevelDomain and SecondLevelDomain.
        /// </summary>
        /// <param name="topLevelDomain">Top-level domain (e.g., "com").</param>
        /// <param name="secondLevelDomain">Second-level domain (e.g., "example").</param>
        /// <returns>List of matching Author entities.</returns>
        Task<IList<Author>> GetByDomainAsync(string topLevelDomain, string secondLevelDomain);

        /// <summary>
        /// Gets authors by TopLevelDomain, SecondLevelDomain, LanguageName, and RegionName.
        /// </summary>
        /// <param name="topLevelDomain">Top-level domain (e.g., "com").</param>
        /// <param name="secondLevelDomain">Second-level domain (e.g., "example").</param>
        /// <param name="languageName">Language name (e.g., "en").</param>
        /// <param name="regionName">Region name (e.g., "US").</param>
        /// <returns>List of matching Author entities.</returns>
        Task<IList<Author>> GetByDomainAndLocaleAsync(string topLevelDomain, string secondLevelDomain, string languageName, string regionName);

        /// <summary>
        /// Gets all authors whose EmailAddress matches the specified email.
        /// </summary>
        /// <param name="emailAddress">The user's email address (e.g., "user@example.com").</param>
        /// <returns>List of matching Author entities.</returns>
        Task<IList<Author>> GetByEmailAsync(string emailAddress);

        /// <summary>
        /// Gets a page of all authors ordered by AuthorName and then by id for stable paging.
        /// </summary>
        /// <param name="page">The 1-based page number.</param>
        /// <param name="pageSize">The number of results per page.</param>
        /// <returns>Page of Author entities ordered by AuthorName, id.</returns>
        Task<IList<Author>> GetAllPagedAsync(int page, int pageSize);
    }
}
