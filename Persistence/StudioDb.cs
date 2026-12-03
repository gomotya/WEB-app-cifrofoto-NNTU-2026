using Cifrofoto.Coursework.Models;
using Microsoft.EntityFrameworkCore;

namespace Cifrofoto.Coursework.Persistence;

public class StudioDb(DbContextOptions<StudioDb> options) : DbContext(options)
{
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<ServiceCategory> ServiceCategories => Set<ServiceCategory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>().HasIndex(client => client.Phone).IsUnique();
        modelBuilder.Entity<ServiceCategory>().HasIndex(category => category.Name).IsUnique();
        modelBuilder.Entity<ServiceCategory>().HasData(
            new ServiceCategory { Id = 1, Name = "Фото на документы" });
    }
}
