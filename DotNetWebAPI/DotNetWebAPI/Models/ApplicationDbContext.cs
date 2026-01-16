using DotNetWebAPI.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace DotNetWebAPI.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Product> Products { get; set; }

        //seeders

        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Laptop", Description = "A high-performance laptop", Price = 999.99f },
                new Product { Id = 2, Name = "Smartphone", Description = "A latest model smartphone", Price = 699.99f },
                new Product { Id = 3, Name = "Headphones", Description = "Noise-cancelling headphones", Price = 199.99f }
            );
        }
    }
}
