using Microsoft.EntityFrameworkCore;
using ReportingService.Models;

namespace ReportingService.Data;

public class ReportingDbContext : DbContext
{
    public ReportingDbContext(DbContextOptions<ReportingDbContext> options)
        : base(options) { }

    public DbSet<ProductChangeLog> ProductChangeLogs => Set<ProductChangeLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ProductChangeLog>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.Property(p => p.EventType)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(p => p.Price)
                .HasColumnType("numeric(18,2)");

            entity.Property(p => p.Category)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasIndex(p => p.ProductId);

            entity.HasIndex(p => p.OccurredAt);

            entity.HasIndex(p => p.MessageId).IsUnique();
        });
    }
}
