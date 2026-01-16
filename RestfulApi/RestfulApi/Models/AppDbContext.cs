using Microsoft.EntityFrameworkCore;

namespace RestfulApi.Models
{
    public class DbContextOptions :DbContext
    {
        public DbContextOptions(DbContextOptions<Product> options) : base(options)
        {
        }
    }
}
