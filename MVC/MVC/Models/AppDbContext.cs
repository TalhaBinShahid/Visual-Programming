using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace MVC.Models
{
    public class AppDbContext : DbContext
    {
        public DbSet<Post> Posts { get; set; }
        public AppDbContext() : base("DefaultConnection")
        { }
    }
}