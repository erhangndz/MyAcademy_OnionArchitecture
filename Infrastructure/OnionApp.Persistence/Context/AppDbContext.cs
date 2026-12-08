using Microsoft.EntityFrameworkCore;
using OnionApp.Domain.Entities;

namespace OnionApp.Persistence.Context
{
    public class AppDbContext: DbContext
    {

        public AppDbContext(DbContextOptions options): base(options)
        {
            
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
    }
}
