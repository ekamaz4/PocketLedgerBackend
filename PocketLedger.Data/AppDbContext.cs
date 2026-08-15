using Microsoft.EntityFrameworkCore;
using PocketLedger.Entities;
using PocketLedger.Entities.Enums;

namespace PocketLedger.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
            entity.Property(c => c.Color).HasMaxLength(20);
            entity.Property(c => c.Type).HasConversion<string>().HasMaxLength(20);
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Amount).HasPrecision(18, 2).IsRequired();
            entity.Property(t => t.Note).HasMaxLength(500);
            entity.Property(t => t.Type).HasConversion<string>().HasMaxLength(20);
            entity.HasOne(t => t.Category)
                .WithMany(c => c.Transactions)
                .HasForeignKey(t => t.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(t => t.OccurredAt);
            entity.HasIndex(t => t.CategoryId);
        });
    }
}
