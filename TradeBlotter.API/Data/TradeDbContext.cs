using Microsoft.EntityFrameworkCore;
using TradeBlotter.API.Models;

namespace TradeBlotter.API.Data
{
    public class TradeDbContext: DbContext
    {
        public TradeDbContext(DbContextOptions<TradeDbContext> options): base(options)
        {
        }

        public DbSet<Trade>Trades { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Trade>(entity =>
                {
                    entity.Property(t => t.Price)
                          .HasPrecision(18, 4);

                    entity.Property(t => t.Side)
                          .HasConversion<string>();

                    entity.Property(t => t.State)
                          .HasConversion<string>();

                    entity.HasIndex(t => t.Reference).IsUnique();
                });
        }

    }
}
