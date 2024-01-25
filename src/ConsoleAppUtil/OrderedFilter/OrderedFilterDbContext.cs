using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace ConsoleAppUtil.OrderedFilter;

public class OrderedFilterDbContext : DbContext
{
    private static readonly JsonSerializerOptions s_serializerOptions = new();
    
    public DbSet<BusinessObject> BusinessObjects { get; set; }
    public DbSet<Filter> Filters { get; set; }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "OrderedFilter");
        if (!Directory.Exists(path))
        {
            Directory.CreateDirectory(path);
        }
        optionsBuilder.UseSqlite($"Data Source={path}\\filter.sqlite");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BusinessObject>()
            .ToTable("BusinessObjects")
            ;

        modelBuilder.Entity<BusinessObject>()
            .HasKey(x => x.Id)
            ;
        
        modelBuilder.Entity<Filter>()
            .ToTable("Filters")
            ;

        modelBuilder.Entity<Filter>()
            .Property(x => x.Parameters)
            .HasConversion(
                to => JsonSerializer.Serialize(to, s_serializerOptions),
                from => JsonSerializer.Deserialize<IEnumerable<string>>(from, s_serializerOptions)
            )
            ;

        modelBuilder.Entity<Filter>()
            .HasOne(x => x.BusinessObject)
            .WithMany()
            .HasForeignKey(x => x.BusinessObjectId)
            ;

        modelBuilder.Entity<Filter>()
            .HasMany(x => x.Conditions)
            .WithOne(x => x.Parent)
            .HasForeignKey(x => x.ParentId)
            .OnDelete(DeleteBehavior.Cascade)
            ;
    }
}