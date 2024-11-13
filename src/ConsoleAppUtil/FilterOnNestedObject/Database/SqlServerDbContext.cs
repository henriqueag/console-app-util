using ConsoleAppUtil.FilterOnNestedObject.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConsoleAppUtil.FilterOnNestedObject.Database;

public class SqlServerDbContext : DbContext
{
    public DbSet<Customer> Customers { get; set; } = null!;
    public DbSet<Order> Orders { get; set; } = null!;
    public DbSet<OrderItem> OrderItems { get; set; } = null!;
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var connectionStringBuilder = new SqlConnectionStringBuilder
        {
            DataSource = "(localdb)\\mssqllocaldb",
            InitialCatalog = "filter_on_nested_object",
            UserID = "sa",
            Password = "admin"
        };

        optionsBuilder.UseSqlServer(connectionStringBuilder.ConnectionString);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureCustomer(modelBuilder.Entity<Customer>());
        ConfigureOrder(modelBuilder.Entity<Order>());
        ConfigureOrderItem(modelBuilder.Entity<OrderItem>());
    }

    private static void ConfigureCustomer(EntityTypeBuilder<Customer> builder)
    {
        builder.HasKey(x => x.CustomerId);

        builder.HasData(DataLoader.LoadCustomers());
    }
    
    private static void ConfigureOrder(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(x => x.OrderId);
        
        builder.HasData(DataLoader.LoadOrders());

        builder.HasOne(x => x.Customer)
            .WithMany()
            .HasForeignKey(x => x.CustomerId);
        
        builder.HasMany(x => x.OrderItems)
            .WithOne()
            .HasForeignKey(x => x.OrderId);
    }
    
    private static void ConfigureOrderItem(EntityTypeBuilder<OrderItem> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.HasData(DataLoader.LoadOrderItems());
    }
}