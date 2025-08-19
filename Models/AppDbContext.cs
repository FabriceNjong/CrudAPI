using Microsoft.EntityFrameworkCore;

namespace CrudApi.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products => Set<Product>(); // will become a table
    }
}