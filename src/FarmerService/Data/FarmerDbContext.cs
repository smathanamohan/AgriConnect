using Microsoft.EntityFrameworkCore;
using FarmerService.Models;

namespace FarmerService.Data
{
    public class FarmerDbContext : DbContext
    {
        public FarmerDbContext(DbContextOptions<FarmerDbContext> options)
            : base(options)
        {
        }

        public DbSet<Farmer> Farmers { get; set; }

        public DbSet<FarmerRequest> FarmerRequests { get; set; }

        public DbSet<CropListing> CropListings { get; set; }

        public DbSet<Order> Orders { get; set; }
    }
}