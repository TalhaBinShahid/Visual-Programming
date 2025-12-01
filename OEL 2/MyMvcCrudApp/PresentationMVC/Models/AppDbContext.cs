using System.Collections.Generic;
using System.Data.Entity;

namespace PresentationMVC.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base("DefaultConnection") { }

        public DbSet<Product> Products { get; set; }
    }
}
