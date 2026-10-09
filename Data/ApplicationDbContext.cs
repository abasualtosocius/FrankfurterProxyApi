using Microsoft.EntityFrameworkCore;
using FrankfurterProxyApi.Models;

namespace FrankfurterProxyApi.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Currency> Currencies => Set<Currency>();
    public DbSet<ExchangeRate> ExchangeRates => Set<ExchangeRate>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Currency>()
            .HasIndex(c => c.Symbol)
            .IsUnique();

        modelBuilder.Entity<ExchangeRate>()
            .HasOne(e => e.BaseCurrencyNavigation)
            .WithMany(c => c.BaseRates)
            .HasForeignKey(e => e.BaseCurrency)
            .HasPrincipalKey(c => c.Symbol)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ExchangeRate>()
            .HasOne(e => e.TargetCurrencyNavigation)
            .WithMany(c => c.TargetRates)
            .HasForeignKey(e => e.TargetCurrency)
            .HasPrincipalKey(c => c.Symbol)
            .OnDelete(DeleteBehavior.Restrict);
    }
}