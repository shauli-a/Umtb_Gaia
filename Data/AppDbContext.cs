using Microsoft.EntityFrameworkCore;
using Umtb_Gaia.Models;

namespace Umtb_Gaia.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Operation> Operations { get; set; } = null!;
        public DbSet<OperationHistory> OperationHistory { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Operation>()
                .HasIndex(o => o.Name)
                .IsUnique();

            base.OnModelCreating(modelBuilder);
        }
    }
}
