using Microsoft.EntityFrameworkCore;
using Capstone.api.Models;

namespace Capstone.api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        // creates countries in db
        public DbSet<Country> Countries { get; set; }

        //enforces only one entry per country code
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Country>()
                .HasIndex(c => c.Code)
                .IsUnique();
        }
    }
    
}
