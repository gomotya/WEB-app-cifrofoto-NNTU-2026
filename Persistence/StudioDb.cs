using Cifrofoto.Coursework.Models;
using Microsoft.EntityFrameworkCore;

namespace Cifrofoto.Coursework.Persistence;

public class StudioDb(DbContextOptions<StudioDb> options) : DbContext(options)
{
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<ServiceCategory> ServiceCategories => Set<ServiceCategory>();
    public DbSet<PrintFormat> PrintFormats => Set<PrintFormat>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>().HasIndex(client => client.Phone).IsUnique();
        modelBuilder.Entity<ServiceCategory>().HasIndex(category => category.Name).IsUnique();
        modelBuilder.Entity<ServiceCategory>().HasData(
            new ServiceCategory { Id = 1, Name = "Фото на документы" });

        modelBuilder.Entity<PrintFormat>(format =>
        {
            format.ToTable(table => table.HasCheckConstraint(
                "CK_PrintFormats_PositiveDimensions", "WidthMm > 0 AND HeightMm > 0"));
            format.HasIndex(item => new { item.WidthMm, item.HeightMm }).IsUnique();
            format.HasData(new PrintFormat { Id = 1, WidthMm = 35, HeightMm = 45 });
        });
    }
}
