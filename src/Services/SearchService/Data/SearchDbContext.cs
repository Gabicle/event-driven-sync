using Microsoft.EntityFrameworkCore;
using SearchService.Models;

namespace SearchService.Data;

public class SearchDbContext : DbContext
{
    public SearchDbContext(DbContextOptions<SearchDbContext> options)
        : base(options) { }

    public DbSet<ProductIndex> ProductIndex => Set<ProductIndex>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ProductIndex>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(p => p.Description)
                .HasMaxLength(1000);

            entity.Property(p => p.Price)
                .HasColumnType("numeric(18,2)");

            entity.Property(p => p.Category)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasIndex(p => p.Name);

            entity.HasIndex(p => p.Category);
        });
    }
}
