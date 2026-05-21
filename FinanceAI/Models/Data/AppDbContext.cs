using Microsoft.EntityFrameworkCore;
using FinanceAI.Models;

namespace FinanceAI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Expense> Expenses { get; set; }
    }
}