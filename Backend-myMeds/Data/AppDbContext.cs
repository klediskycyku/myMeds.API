using Microsoft.EntityFrameworkCore;
using Backend_myMeds.Models;

namespace Backend_myMeds.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Medicine> Medicines { get; set; }
    }
}