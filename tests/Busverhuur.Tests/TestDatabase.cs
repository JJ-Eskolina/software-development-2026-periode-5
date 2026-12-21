using Busverhuur.Core.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Busverhuur.Tests;

/// <summary>
/// A fresh SQLite database that lives in memory for the duration of one test.
/// It uses the real SQLite engine and the real migrations, so constraints such as
/// foreign keys and unique indexes behave exactly as they do in the application.
/// </summary>
public sealed class TestDatabase : IDisposable
{
    // An in-memory SQLite database exists only while its connection stays open.
    private readonly SqliteConnection _connection;

    public TestDatabase()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        using var context = CreateContext();
        context.Database.Migrate();
    }

    /// <summary>Creates a new context on the same database, like a new web request would.</summary>
    public BusverhuurContext CreateContext() =>
        new(new DbContextOptionsBuilder<BusverhuurContext>().UseSqlite(_connection).Options);

    public void Dispose() => _connection.Dispose();
}
