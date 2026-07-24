using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace Practice.Models.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options) // Primary constructor that takes DbContextOptions and passes it to the base DbContext class
    {
        public DbSet<User> Users { get; set;  } 
        public DbSet<Product> Products { get; set; }
    }
}
