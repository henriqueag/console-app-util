using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ConsoleAppUtil.UnitTests;

public class FakeEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FullName { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class InMemoryDbContext(DbContextOptions options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<FakeEntity>().ToTable("FakeEntity");
        modelBuilder.Entity<FakeEntity>().HasKey(x => x.Id);
    }
}

public class InMemoryDbContextFactory : IDisposable
{
    private readonly SqliteConnection _connection;

    public InMemoryDbContextFactory()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var dbContextOptions = new DbContextOptionsBuilder()
            .UseSqlite(_connection)
            .Options;

        Context = new InMemoryDbContext(dbContextOptions);

        Context.Database.EnsureCreated();
    }

    public InMemoryDbContext Context { get; }

    public void Dispose()
    {
        Context.Database.EnsureDeleted();
        _connection.Close();

        _connection.Dispose();
        Context.Dispose();

        GC.SuppressFinalize(this);
    }
}

public class TestClass(InMemoryDbContextFactory inMemoryDbContextFactory) : IClassFixture<InMemoryDbContextFactory>
{
    private readonly InMemoryDbContext _dbContext = inMemoryDbContextFactory.Context;

    [Fact]
    public void TestA()
    {
        FakeEntity[] data =
        [
            new FakeEntity { FullName = "Test 1" },
            new FakeEntity { FullName = "Test 2" },
            new FakeEntity { FullName = "Test 3" }
        ];
        var set =_dbContext.Set<FakeEntity>();
        
        set.AddRange(data);
        _dbContext.SaveChanges();

        var item = set.FirstOrDefault(x => x.Id == data[0].Id);
        
        Assert.NotNull(item);
    }
}