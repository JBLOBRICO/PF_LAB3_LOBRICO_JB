using Microsoft.EntityFrameworkCore;
using PF_LAB3.Models;

namespace PF_LAB3.Data
{
    public class GreedDbContext : DbContext
    {
        public GreedDbContext(DbContextOptions<GreedDbContext> options)
            : base(options)
        {
        }

        // Link the Card model to EF
        public DbSet<Card> Cards { get; set; }
    }
}
