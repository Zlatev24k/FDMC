using Microsoft.EntityFrameworkCore;

namespace FDMC.Models
{
    public class FDMCDbContext : DbContext
    {
        public DbSet<Cat> Cats { get; set; }
        public FDMCDbContext(DbContextOptions<FDMCDbContext> option)
            : base(option)
        {
        }
    }
}
