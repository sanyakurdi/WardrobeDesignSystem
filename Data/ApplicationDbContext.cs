using Microsoft.EntityFrameworkCore;
using WardrobeDesignSystem.Models;

namespace WardrobeDesignSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }

        public DbSet<Wardrobe> Wardrobes { get; set; }
        public DbSet<Material> Materials { get; set; }
        public DbSet<Order> Orders { get; set; }
    }
}