using FixedIncomeManager.Models;
using Microsoft.EntityFrameworkCore;

namespace FixedIncomeManager.Persistence;
internal class AppDbContext : DbContext
{
    /// <summary>
    /// The complexity of .NET dependency injection (DI) makes no sense in this tiny project.
    /// </summary>
    internal static string? ConnectionString { get; set; }
    public DbSet<RateModel> Rates { get; set; }
    public DbSet<AssetModel> Assets { get; set; }
    public DbSet<Holiday> Holydays { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlite(ConnectionString);
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AssetModel>()
            .HasQueryFilter(asset => asset.Expiration >= DateTime.Today);
    }
}
