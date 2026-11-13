using Microsoft.EntityFrameworkCore;
using OfficerService.Models;

namespace OfficerService.Data;

public class OfficerDbContext : DbContext
{
    public OfficerDbContext(DbContextOptions<OfficerDbContext> options) : base(options) { }

    public DbSet<Verification> Verifications => Set<Verification>();
    public DbSet<Recommendation> Recommendations => Set<Recommendation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Verification>().Property(v => v.TotalPrice).HasPrecision(18, 2);
        modelBuilder.Entity<Verification>().HasIndex(v => v.QuotationId).IsUnique();
    }
}
