using Microsoft.EntityFrameworkCore;
using PurchaseTransactions.Api.Models;

namespace PurchaseTransactions.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.Property(e => e.PurchaseAmountUsd).HasPrecision(18, 2);
        });
    }
}
