using BackendApi.Tests.Fixtures;
using Xunit;

namespace BackendApi.Tests;

/// <summary>
///     Collection definition for tests that need database access
///     This ensures that tests using the database fixture don't run in parallel
/// </summary>
[CollectionDefinition("Database")]
public class DatabaseCollection : ICollectionFixture<DatabaseFixture>
{
    // This class has no code, and is never created. Its purpose is to be the place
    // to apply [CollectionDefinition] and all the ICollectionFixture<> interfaces.
}