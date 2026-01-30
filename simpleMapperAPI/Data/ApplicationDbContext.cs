using Microsoft.EntityFrameworkCore;

namespace simpleMapperAPI.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    public DbSet<Models.GeographicFeature> GeographicFeatures { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Models.GeographicFeature>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FeatureName).HasMaxLength(200);
            entity.Property(e => e.Class).HasMaxLength(100);
            entity.Property(e => e.County).HasMaxLength(100);
            entity.Property(e => e.State).HasMaxLength(100);
            entity.Property(e => e.Map).HasMaxLength(200);
            entity.Property(e => e.Latitude);
            entity.Property(e => e.Longitude);

            entity.HasIndex(e => e.GazId);
            entity.HasIndex(e => e.FeatureName);
            entity.HasIndex(e => e.State);

        });
    }
}

