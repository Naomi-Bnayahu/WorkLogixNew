using Microsoft.EntityFrameworkCore;
using WorkLogixNew.Core.Entities;

namespace WorkLogixNew.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Detail> Details { get; set; }
        public DbSet<Lead> Leads { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Detail>()
                .Property(d => d.Price)
                .HasPrecision(18, 2); 
        }

    }
}

