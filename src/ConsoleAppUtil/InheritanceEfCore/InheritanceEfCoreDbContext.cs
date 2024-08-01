using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConsoleAppUtil.InheritanceEfCore;

public class InheritanceEfCoreDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Connector> Connectors { get; set; } = null!;
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureConnector(modelBuilder.Entity<Connector>())
            .ConfigureNativeConnector(modelBuilder.Entity<NativeConnector>())
            .ConfigureJsonConnector(modelBuilder.Entity<JsonConnector>());
    }

    private InheritanceEfCoreDbContext ConfigureConnector(EntityTypeBuilder<Connector> builder)
    {
        builder.ToTable(nameof(Connector));
        
        builder.HasKey(x => x.Id);
        
        builder.HasDiscriminator(x => x.Type)
            .HasValue<NativeConnector>(NativeConnector.ConnectorType)
            .HasValue<JsonConnector>(JsonConnector.ConnectorType);
        
        return this;
    }

    private InheritanceEfCoreDbContext ConfigureNativeConnector(EntityTypeBuilder<NativeConnector> builder)
    {
        builder.Property(x => x.Uri)
            .HasConversion(
                to => to.AbsoluteUri,
                from => new Uri(from, UriKind.Absolute)
            )
            .IsRequired();
        
        return this;
    }
    
    private InheritanceEfCoreDbContext ConfigureJsonConnector(EntityTypeBuilder<JsonConnector> builder)
    {
        var options = new JsonSerializerOptions();
        builder.Property(x => x.Data)
            .HasConversion(
                to => JsonSerializer.Serialize(to, options),
                from => JsonSerializer.Deserialize<IReadOnlyDictionary<string, object>>(from, options)!
            )
            .IsRequired();
        
        return this;
    }
}