
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using LandMapping.Models;
namespace LandMapping.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<HistoricalArea> HistoricalAreas { get; set; }

        public DbSet<CurrentArea> CurrentAreas { get; set; }

        public DbSet<AreaBoundary> AreaBoundaries { get; set; }

        public DbSet<HistoricalAreaMapping> HistoricalAreaMappings { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // HistoricalArea to AreaBoundary (One-to-One)
            builder.Entity<HistoricalArea>()
                .HasOne(h => h.AreaBoundary)
                .WithOne(b => b.HistoricalArea)
                .HasForeignKey<AreaBoundary>(b => b.HistoricalAreaId);

            // HistoricalArea to HistoricalAreaMapping (One-to-Many)
            builder.Entity<HistoricalAreaMapping>()
                .HasOne(m => m.HistoricalArea)
                .WithMany(h => h.AreaMappings)
                .HasForeignKey(m => m.HistoricalAreaId);

            // CurrentArea to HistoricalAreaMapping (One-to-Many)
            builder.Entity<HistoricalAreaMapping>()
                .HasOne(m => m.CurrentArea)
                .WithMany(c => c.AreaMappings)
                .HasForeignKey(m => m.CurrentAreaId);

            // Prevent duplicate mappings
            builder.Entity<HistoricalAreaMapping>()
                .HasIndex(m => new
                {
                    m.HistoricalAreaId,
                    m.CurrentAreaId
                })
                .IsUnique();
        }

    }
}
