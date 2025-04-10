using Microsoft.EntityFrameworkCore;

namespace CoinCalculator.Models
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        public virtual DbSet<Coin> Coins { get; set; }

        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<ResetToken> ResetToken { get; set; }
    }
}
