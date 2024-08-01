using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ConsoleAppUtil.InheritanceEfCore;

public class InheritanceEfCoreDbContextFactory : IDisposable
{
    private readonly SqliteConnection _connection;

    public InheritanceEfCoreDbContextFactory()
    {
        _connection = new SqliteConnection("Data Source=:memory:;");
        _connection.Open();

        var dbContextOptions = new DbContextOptionsBuilder()
            .UseSqlite(_connection)
            .Options;

        Context = new InheritanceEfCoreDbContext(dbContextOptions);

        Context.Database.EnsureCreated();
    }

    public InheritanceEfCoreDbContext Context { get; }

    public void Dispose()
    {
        Context.Database.EnsureDeleted();
        _connection.Close();

        _connection.Dispose();
        Context.Dispose();

        GC.SuppressFinalize(this);
    }
}