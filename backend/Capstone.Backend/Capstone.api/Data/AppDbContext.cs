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
    }
    
}
