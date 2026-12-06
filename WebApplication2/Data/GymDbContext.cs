using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using WebApplication2.Models;

namespace WebApplication2.Data
{
    public class GymDbContext : DbContext
    {
        public GymDbContext(DbContextOptions<GymDbContext> options)
            : base(options)
        {
        }

        public DbSet<Plan> Plans { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Plan>().HasData(
                new Plan { Id = 1, Name = "Basic", Price = 300 },
                new Plan { Id = 2, Name = "Standard", Price = 500 },
                new Plan { Id = 3, Name = "Premium", Price = 700 }
            );
        }
    }
}