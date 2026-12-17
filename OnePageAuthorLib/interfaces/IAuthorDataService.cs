namespace InkStainedWretch.OnePageAuthorAPI.API
{
    public interface IAuthorDataService
    {
        /// <summary>
        /// Gets the first author matching the provided domain and locale, along with all associated data, as an AuthorResponse.
        /// </summary>
        /// <param name="topLevelDomain">Top-level domain (e.g., "com").</param>
        /// <param name="secondLevelDomain">Second-level domain (e.g., "example").</param>
        /// <param name="languageName">Language name (e.g., "en").</param>
        /// <param name="regionName">Optional region name (e.g., "US").</param>
        /// <returns>AuthorResponse object with all associated data, or null if not found.</returns>
        Task<AuthorResponse?> GetAuthorWithDataAsync(string topLevelDomain, string secondLevelDomain, string languageName, string? regionName = null);

        /// <summary>
        /// Gets all authors for the specified domain, along with all associated data, as an array of AuthorApiResponse objects.
        /// </summary>
        /// <param name="topLevelDomain">Top-level domain (e.g., "com").</param>
        /// <param name="secondLevelDomain">Second-level domain (e.g., "example").</param>
        /// <returns>Array of AuthorApiResponse objects with all associated data, or empty array if none found.</returns>
        Task<List<AuthorApiResponse>> GetAuthorsByDomainAsync(string topLevelDomain, string secondLevelDomain);

        /// <summary>
        /// Gets all authors whose EmailAddress matches the specified email, along with all associated data.
        /// </summary>
        /// <param name="emailAddress">The user's email address (e.g., "user@example.com").</param>
        /// <returns>Array of AuthorApiResponse objects with all associated data, or empty array if none found.</returns>
        Task<List<AuthorApiResponse>> GetAuthorsByEmailAsync(string emailAddress);

        /// <summary>
        /// Gets a paged list of all authors, along with all associated data.
        /// </summary>
        /// <param name="page">The 1-based page number to retrieve.</param>
        /// <param name="pageSize">The number of results per page (defaults to 10).</param>
        /// <returns>Paged list of AuthorApiResponse objects with all associated data.</returns>
        Task<List<AuthorApiResponse>> GetAllAuthorsPagedAsync(int page, int pageSize = 10);

        /// <summary>
        /// Gets the first author matching the provided domain and locale, along with all
        /// associated data and an optional featured book for the homepage hero experiment.
        /// The <see cref="AuthorResponse.FeaturedBook"/> field is populated only when the
        /// author has a book explicitly tagged with <c>IsFeaturedHeroBook = true</c>.
        /// No fallback or automatic book selection is performed.
        /// </summary>
        /// <param name="topLevelDomain">Top-level domain (e.g., "com").</param>
        /// <param name="secondLevelDomain">Second-level domain (e.g., "example").</param>
        /// <param name="languageName">Language name (e.g., "en").</param>
        /// <param name="regionName">Optional region name (e.g., "US").</param>
        /// <returns>
        /// <see cref="AuthorResponse"/> with <see cref="AuthorResponse.FeaturedBook"/> populated
        /// when a featured hero book is configured, or <c>null</c> if the author is not found.
        /// </returns>
        Task<AuthorResponse?> GetHomepageDataAsync(string topLevelDomain, string secondLevelDomain, string languageName, string? regionName = null);

        /// <summary>
        /// Gets an author and its books by author document ID for administrative editing.
        /// </summary>
        Task<AuthorAdminData?> GetAdminAuthorAsync(Guid authorId);

        /// <summary>
        /// Saves author fields and synchronizes its books for administrative editing.
        /// </summary>
        Task<AuthorAdminData?> SaveAdminAuthorAsync(Guid authorId, AuthorAdminData data);
    }
}
