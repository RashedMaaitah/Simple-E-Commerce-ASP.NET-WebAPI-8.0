using E_Commerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Persistence;

public class AppDbContext(
    DbContextOptions<AppDbContext> options
    ) : DbContext(options)
{

    public DbSet<Product> Products => Set<Product>();
    //public DbSet<Order> Orders => Set<Order>();
    //public DbSet<Cart> Carts => Set<Cart>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
