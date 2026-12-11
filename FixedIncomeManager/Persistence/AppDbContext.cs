using FixedIncomeManager.Models;
using Microsoft.EntityFrameworkCore;

namespace FixedIncomeManager.Persistence
{
    public class AppDbContext : DbContext
    {
        public DbSet<FixedIncomeModel> Bonds { get; set; }
        public DbSet<RateModel> FinancialRates { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.UseSqlite("Data Source=fixedIncome.db"); //TODO deixar no config
    }
}
