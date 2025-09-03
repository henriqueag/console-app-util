using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace ConsoleAppUtil.Filter.Database;

public class FilterDbContext : DbContext
{
    public DbSet<BusinessObject> BusinessObjects { get; set; } = null!;
    public DbSet<Filter> Filters { get; set; } = null!;
    
    public static FilterDbContext New()
    {
        var context = new FilterDbContext();

        var pendingMigrations = context.Database.GetPendingMigrations();
        if (pendingMigrations.Any())
        {
            context.Database.Migrate();
        }

        return context;
    }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite(@"Data Source=C:\Temp\console-app-util\src\ConsoleAppUtil\Filter\Database\filters.sqlite");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Filter>(builder =>
        {
            builder.ToTable("Filters");
            
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Operator)
                .HasConversion(
                    toProvider => toProvider.ToString(),
                    fromProvider => Enum.Parse<OperatorType>(fromProvider)
                );
            
            builder.Property(x => x.Operator)
                .HasConversion<EnumToStringConverter<OperatorType>>();

            builder.Property(x => x.Parameters)
                .HasConversion(
                    toProvider => JsonSerializer.Serialize(toProvider, JsonSerializerOptions.Default),
                    fromProvider => JsonSerializer.Deserialize<ICollection<string>>(fromProvider, JsonSerializerOptions.Default)
                );
            
            builder.Property(x => x.Values)
                .HasConversion(
                    toProvider => JsonSerializer.Serialize(toProvider, JsonSerializerOptions.Default),
                    fromProvider => JsonSerializer.Deserialize<ICollection<object>>(fromProvider, JsonSerializerOptions.Default)
                );
            
            builder.HasOne(x => x.Parent)
                .WithMany(x => x.Conditions)
                .HasForeignKey(x => x.ParentId)
                .OnDelete(DeleteBehavior.Restrict);
            
            builder.HasOne(x => x.BusinessObject)
                .WithMany()
                .HasForeignKey(x => x.BusinessObjectId)
                .OnDelete(DeleteBehavior.Cascade);
        });
        
        modelBuilder.Entity<BusinessObject>(builder =>
        {
            builder.ToTable("BusinessObjects");
            
            builder.HasKey(x => x.Id);
        });
    }
}