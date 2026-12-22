using FixedIncomeManager.Models;
using Microsoft.EntityFrameworkCore;

namespace FixedIncomeManager.Persistence
{
    internal class AppDbContext : DbContext
    {
        public DbSet<AssetModel> Bonds { get; set; }
        public DbSet<RateModel> FinancialRates { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.UseSqlite("Data Source=fixedIncome.db"); //TODO deixar no config
    }
}
