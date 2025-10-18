using Microsoft.EntityFrameworkCore;
using CornerStore.Models;
using System.Security.Cryptography.X509Certificates;
public class CornerStoreDbContext : DbContext
{

    public CornerStoreDbContext(DbContextOptions<CornerStoreDbContext> context) : base(context) { }

    public DbSet<Cashier> Cashiers => Set<Cashier>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderProduct> OrderProducts => Set<OrderProduct>();





    //allows us to configure the schema when migrating as well as seed data
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, CategoryName = "Snacks" },
            new Category { Id = 2, CategoryName = "Beverages" },
            new Category { Id = 3, CategoryName = "Household" }
        );

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, ProductName = "Chips",     Brand = "CrunchCo", Price = 2.49m, CategoryId = 1 },
            new Product { Id = 2, ProductName = "Soda",      Brand = "FizzUp",   Price = 1.79m, CategoryId = 2 },
            new Product { Id = 3, ProductName = "Paper Towels", Brand = "SoftRoll", Price = 3.99m, CategoryId = 3 }
        );

        modelBuilder.Entity<Cashier>().HasData(
            new Cashier { Id = 1, FirstName = "Ernie", LastName = "Fairchild" },
            new Cashier { Id = 2, FirstName = "Casey", LastName = "Kline" }
        );

        modelBuilder.Entity<Order>().HasData(
            new Order { Id = 1, CashierId = 1, PaidOnDate = null },
            new Order { Id = 2, CashierId = 2, PaidOnDate = new DateTime(2025, 10, 11, 13, 15, 0) }
        );

        modelBuilder.Entity<OrderProduct>().HasData(
            new OrderProduct { Id = 1, OrderId = 1, ProductId = 1, Quantity = 2 },
            new OrderProduct { Id = 2, OrderId = 1, ProductId = 2, Quantity = 1 },
            new OrderProduct { Id = 3, OrderId = 2, ProductId = 3, Quantity = 3 } 
        );
    }
}
