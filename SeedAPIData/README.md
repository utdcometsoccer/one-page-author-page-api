# SeedAPIData

[![.NET](https://img.shields.io/badge/.NET-9.0-blue.svg)](https://dotnet.microsoft.com/download)
[![Build Status](https://github.com/utdcometsoccer/one-page-author-page-api/actions/workflows/main_onepageauthorapi.yml/badge.svg)](https://github.com/utdcometsoccer/one-page-author-page-api/actions/workflows/main_onepageauthorapi.yml)

Console application for seeding the OnePageAuthor database with initial author, book, and article data for development and testing purposes.

## 🚀 Overview

SeedAPIData provides a reliable way to initialize your OnePageAuthor system with sample data including:

- **Author Profiles**: Sample author information with biographies and metadata
- **Book Catalog**: Demo book entries with covers, descriptions, and publication details
- **Article Content**: Sample blog posts and article content
- **Social Media Links**: Author social media profiles and connections
- **Relationships**: Proper linking between authors, books, and articles

## 🏗️ Architecture

- **Runtime**: .NET 9 Console Application
- **Database**: Azure Cosmos DB integration
- **Dependencies**: OnePageAuthorLib for data access services
- **Configuration**: User Secrets for secure connection strings

## 🚀 Quick Start

### Prerequisites

- .NET 9.0 SDK
- Access to OnePageAuthor Azure Cosmos DB
- Proper connection string configuration

### Running the Seeder

```bash
# Navigate to project directory
cd SeedAPIData

# Restore dependencies
dotnet restore

# Build the project
dotnet build

# Run the seeder
dotnet run

```

### Troubleshooting

The seeder resolves `IAuthorRepository` and `IGenericRepository<T>` from the
service collection configured by `AddAuthorRepositories()`. If repository
resolution fails, ensure the seeder is resolving these registered interfaces
rather than the concrete repository implementation types.

## ⚙️ Configuration

### Required Settings

| Variable | Description | Where to Find | Why It's Needed |
|----------|-------------|---------------|-----------------|
| `COSMOSDB_ENDPOINT_URI` | Cosmos DB account endpoint | Azure Portal → Cosmos DB → Keys → URI | Establishes database connection for seeding operations |
| `COSMOSDB_PRIMARY_KEY` | Cosmos DB primary access key | Azure Portal → Cosmos DB → Keys → Primary Key | Authenticates write operations to the database |
| `COSMOSDB_DATABASE_ID` | Database name | Your database name (e.g., "OnePageAuthorDb") | Identifies target database for author, book, and article data |

### Setting Up User Secrets (Recommended)

```bash
cd SeedAPIData
dotnet user-secrets init

# Set required configuration
dotnet user-secrets set "COSMOSDB_ENDPOINT_URI" "https://your-account.documents.azure.com:443/"
dotnet user-secrets set "COSMOSDB_PRIMARY_KEY" "your-cosmos-primary-key"
dotnet user-secrets set "COSMOSDB_DATABASE_ID" "OnePageAuthorDb"

# Verify configuration
dotnet user-secrets list
```

### Alternative: Environment Variables

```bash
export COSMOSDB_ENDPOINT_URI="https://your-account.documents.azure.com:443/"
export COSMOSDB_PRIMARY_KEY="your-cosmos-primary-key"
export COSMOSDB_DATABASE_ID="OnePageAuthorDb"
```

## 📋 Sample Data

The seeder creates the following sample entities:

### Authors

- Multiple author profiles with biographical information
- Professional headshots and cover images
- Social media profiles and website links
- Geographic and demographic diversity

### Books

- Fiction and non-fiction titles
- Complete metadata (ISBN, publication dates, descriptions)
- Cover images and promotional materials
- Author-book relationships

### Articles

- Blog posts and articles
- Various content categories and tags
- Publication dates and reading time estimates
- Author attribution and cross-references

## 🔧 Usage

### Safe Operation

- The seeder uses deterministic IDs and Cosmos DB upserts, so rerunning the same source data updates the same records instead of creating duplicates.
- Records removed from source files are not automatically deleted from Cosmos DB.
- Existing records created by older seeder versions with random IDs are not automatically migrated or deduplicated.
- Includes verification and rollback capabilities
- Provides detailed logging of all operations

### Merge Current Cosmos Data into Seed Files

Run the seeder with `--merge-from-cosmos` to download current author, book,
article, and social data and merge it into the matching JSON files:

```bash
dotnet run -- --merge-from-cosmos
```

This mode uses the configured Cosmos DB account and database but only writes to
local seed JSON files; it does not write to Cosmos DB. Cosmos values replace
matching seed fields, and records found only in Cosmos are appended. Records are
matched by URL where available, with title/date/name fallbacks. If Cosmos
contains multiple copies of a matching record, the most recently updated copy
wins. This does not delete duplicate records from Cosmos DB.

### Verification

After running the seeder:

1. Check Cosmos DB containers for new records
2. Verify data integrity and relationships
3. Test API endpoints with seeded data
4. Review logs for any errors or warnings

### Sample Output

```
Starting API Data Seeding...
📚 Seeding authors... (3 authors created)
📖 Seeding books... (8 books created)  
📰 Seeding articles... (12 articles created)
🔗 Creating relationships...
✅ Seeding completed successfully!
Total records: 23 entities created

```

## 📖 Documentation

- [Complete System Documentation](../Complete-System-Documentation.md)
- [OnePageAuthorLib Documentation](../OnePageAuthorLib/README.md)
- [Database Schema Guide](../README-Documentation.md)

## 🤝 Contributing

1. Fork the repository
2. Create your feature branch (`git checkout -b feature/new-seed-data`)
3. Add your sample data or modify existing entries
4. Commit your changes (`git commit -m 'Add new sample data'`)
5. Push to the branch (`git push origin feature/new-seed-data`)
6. Open a Pull Request
