using Microsoft.EntityFrameworkCore;
using SupplierService.Models;

namespace SupplierService.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }

        public DbSet<FarmerRequest> FarmerRequests { get; set; }

        public DbSet<Quotation> Quotations { get; set; }

        public DbSet<Delivery> Deliveries { get; set; }

        public DbSet<SupplierProfile> SupplierProfiles { get; set; }
    }
}