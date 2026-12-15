using Microsoft.EntityFrameworkCore;
using OnionApp.Domain.Entities;
using OnionApp.Domain.Entities.Common;
using System.Reflection;

namespace OnionApp.Persistence.Context
{
    public class AppDbContext: DbContext
    {

        public AppDbContext(DbContextOptions options): base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Entity<Category>().HasQueryFilter(c => !c.IsDeleted);
            //modelBuilder.Entity<Product>().HasQueryFilter(c => !c.IsDeleted);

            base.OnModelCreating(modelBuilder);

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {

                if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
                {
                    var method = typeof(AppDbContext)
                                  .GetMethod(nameof(SoftDeleteFilter), BindingFlags.Static | BindingFlags.NonPublic)!
                                  .MakeGenericMethod(entityType.ClrType);

                    method.Invoke(null, new object[] { modelBuilder });
                }

            }



        }

        private static void SoftDeleteFilter<T>(ModelBuilder modelBuilder) where T: BaseEntity
        {
            modelBuilder.Entity<T>().HasQueryFilter(x => !x.IsDeleted);
        }


  

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
    }
}
