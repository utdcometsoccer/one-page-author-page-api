using Microsoft.Azure.Cosmos;
using InkStainedWretch.OnePageAuthorAPI.Entities;
using InkStainedWretch.OnePageAuthorAPI.API;

namespace InkStainedWretch.OnePageAuthorAPI.NoSQL
{
    /// <summary>
    /// Repository for Author entities, supports querying by domain and locale properties.
    /// </summary>
    public class AuthorRepository : GenericRepository<Author>, IAuthorRepository
    {
        /// <summary>
        /// Gets authors by TopLevelDomain and SecondLevelDomain where IsDefault is true.
        /// </summary>
        public async Task<IList<Author>> GetByDomainAndDefaultAsync(string topLevelDomain, string secondLevelDomain)
        {
            var query = new QueryDefinition(
                "SELECT * FROM c WHERE c.TopLevelDomain = @tld AND c.SecondLevelDomain = @sld AND c.IsDefault = true")
                .WithParameter("@tld", topLevelDomain)
                .WithParameter("@sld", secondLevelDomain);
            var results = new List<Author>();
            using (var iterator = _container.GetItemQueryIterator<Author>(query))
            {
                while (iterator.HasMoreResults)
                {
                    var response = await iterator.ReadNextAsync();
                    results.AddRange(response.Resource);
                }
            }
            return results;
        }

        /// <summary>
        /// Gets authors by TopLevelDomain and SecondLevelDomain.
        /// </summary>
        public async Task<IList<Author>> GetByDomainAsync(string topLevelDomain, string secondLevelDomain)
        {
            var query = new QueryDefinition(
                "SELECT * FROM c WHERE c.TopLevelDomain = @tld AND c.SecondLevelDomain = @sld")
                .WithParameter("@tld", topLevelDomain)
                .WithParameter("@sld", secondLevelDomain);
            var results = new List<Author>();
            using (var iterator = _container.GetItemQueryIterator<Author>(query))
            {
                while (iterator.HasMoreResults)
                {
                    var response = await iterator.ReadNextAsync();
                    results.AddRange(response.Resource);
                }
            }
            return results;
        }

        public AuthorRepository(Container container) : base(container) { }

        public AuthorRepository(IDataContainer container) : base(container) { }

        public override Task<Author?> GetByIdAsync(Guid id) => GetByDocumentIdAsync(id);

        public override Task<Author> UpdateAsync(Author author) => UpdateByDocumentIdAsync(author);

        public override async Task<bool> DeleteAsync(Guid id)
        {
            var author = await GetByDocumentIdAsync(id);
            if (author == null)
                return false;

            await _container.DeleteItemAsync<Author>(
                author.id,
                new PartitionKey(author.EmailAddress));
            return true;
        }

        public async Task<Author?> GetByDocumentIdAsync(Guid id)
        {
            var query = new QueryDefinition("SELECT * FROM c WHERE c.id = @id")
                .WithParameter("@id", id.ToString());
            using var iterator = _container.GetItemQueryIterator<Author>(query);
            while (iterator.HasMoreResults)
            {
                var response = await iterator.ReadNextAsync();
                var author = response.Resource.FirstOrDefault();
                if (author != null)
                    return author;
            }

            return null;
        }

        public async Task<Author> UpdateByDocumentIdAsync(Author author)
        {
            var authorId = Guid.Parse(author.id);
            var existingAuthors = new List<Author>();
            var query = new QueryDefinition("SELECT * FROM c WHERE c.id = @id")
                .WithParameter("@id", authorId.ToString());
            using (var iterator = _container.GetItemQueryIterator<Author>(query))
            {
                while (iterator.HasMoreResults)
                {
                    var response = await iterator.ReadNextAsync();
                    existingAuthors.AddRange(response.Resource);
                }
            }

            if (existingAuthors.Count == 0)
                throw new InvalidOperationException($"Author '{authorId}' was not found.");

            var currentAtTargetPartition = existingAuthors
                .FirstOrDefault(existing => existing.EmailAddress == author.EmailAddress);

            if (currentAtTargetPartition == null)
            {
                await _container.CreateItemAsync(author, new PartitionKey(author.EmailAddress));
            }
            else
            {
                await _container.ReplaceItemAsync(
                    author,
                    author.id,
                    new PartitionKey(currentAtTargetPartition.EmailAddress));
            }

            foreach (var existing in existingAuthors.Where(existing => existing.EmailAddress != author.EmailAddress))
            {
                await _container.DeleteItemAsync<Author>(
                    existing.id,
                    new PartitionKey(existing.EmailAddress));
            }

            return author;
        }

        /// <summary>
        /// Gets authors by TopLevelDomain, SecondLevelDomain, LanguageName, and RegionName.
        /// </summary>
        /// <param name="topLevelDomain">Top-level domain (e.g., "com").</param>
        /// <param name="secondLevelDomain">Second-level domain (e.g., "example").</param>
        /// <param name="languageName">Language name (e.g., "en").</param>
        /// <param name="regionName">Region name (e.g., "US").</param>
        /// <returns>List of matching Author entities.</returns>
        public async Task<IList<Author>> GetByDomainAndLocaleAsync(string topLevelDomain, string secondLevelDomain, string languageName, string regionName)
        {
            var query = new QueryDefinition(
                "SELECT * FROM c WHERE c.TopLevelDomain = @tld AND c.SecondLevelDomain = @sld AND c.LanguageName = @lang AND c.RegionName = @region")
                .WithParameter("@tld", topLevelDomain)
                .WithParameter("@sld", secondLevelDomain)
                .WithParameter("@lang", languageName)
                .WithParameter("@region", regionName);
            var results = new List<Author>();
            using (var iterator = _container.GetItemQueryIterator<Author>(query))
            {
                while (iterator.HasMoreResults)
                {
                    var response = await iterator.ReadNextAsync();
                    results.AddRange(response.Resource);
                }
            }
            return results;
        }

        /// <summary>
        /// Gets all authors whose EmailAddress matches the specified email.
        /// </summary>
        /// <param name="emailAddress">The user's email address.</param>
        /// <returns>List of matching Author entities.</returns>
        public async Task<IList<Author>> GetByEmailAsync(string emailAddress)
        {
            var query = new QueryDefinition(
                "SELECT * FROM c WHERE c.EmailAddress = @email")
                .WithParameter("@email", emailAddress);
            var results = new List<Author>();
            using (var iterator = _container.GetItemQueryIterator<Author>(query))
            {
                while (iterator.HasMoreResults)
                {
                    var response = await iterator.ReadNextAsync();
                    results.AddRange(response.Resource);
                }
            }
            return results;
        }

        /// <summary>
        /// Gets a page of all authors ordered by AuthorName then id for stable paging.
        /// </summary>
        public async Task<IList<Author>> GetAllPagedAsync(int page, int pageSize)
        {
            int offset = (page - 1) * pageSize;
            var query = new QueryDefinition(
                "SELECT * FROM c ORDER BY c.AuthorName, c.id OFFSET @offset LIMIT @limit")
                .WithParameter("@offset", offset)
                .WithParameter("@limit", pageSize);
            var results = new List<Author>();
            using (var iterator = _container.GetItemQueryIterator<Author>(query))
            {
                while (iterator.HasMoreResults)
                {
                    var response = await iterator.ReadNextAsync();
                    results.AddRange(response.Resource);
                }
            }
            return results;
        }
    }
}
