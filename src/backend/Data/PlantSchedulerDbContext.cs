using Microsoft.EntityFrameworkCore;
using PlantScheduler.Models;

namespace PlantScheduler.Data;

public class PlantSchedulerDbContext : DbContext
{
    public PlantSchedulerDbContext(DbContextOptions<PlantSchedulerDbContext> options)
        : base(options)
    {
    }

    public DbSet<Plant> Plants { get; set; }
    public DbSet<Watering> Waterings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Plant entity
        modelBuilder.Entity<Plant>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Name).IsRequired().HasMaxLength(200);
            entity.Property(p => p.LatinName).HasMaxLength(200);
            entity.Property(p => p.WaterEveryNDays).IsRequired();
            entity.Property(p => p.StartDate).IsRequired();

            // Configure one-to-many relationship
            entity.HasMany(p => p.Waterings)
                  .WithOne(w => w.Plant)
                  .HasForeignKey(w => w.PlantId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure Watering entity
        modelBuilder.Entity<Watering>(entity =>
        {
            entity.HasKey(w => w.Id);
            entity.Property(w => w.PlantId).IsRequired();
            entity.Property(w => w.WateringDate).IsRequired();
            entity.Property(w => w.Notes).HasMaxLength(1000);

            // Create indexes
            entity.HasIndex(w => w.PlantId);
            entity.HasIndex(w => w.WateringDate);
        });
    }
}
