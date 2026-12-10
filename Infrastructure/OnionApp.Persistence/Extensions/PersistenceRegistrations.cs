using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OnionApp.Application.Interfaces.PersistenceContracts;
using OnionApp.Persistence.Context;
using OnionApp.Persistence.Interceptors;
using OnionApp.Persistence.Repositories;
using OnionApp.Persistence.UOW;

namespace OnionApp.Persistence.Extensions
{
    public static class PersistenceRegistrations
    {

        public static void AddPersistence(this IServiceCollection services, IConfiguration configuration)
        {

            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));

                options.AddInterceptors(new AuditDbContextInterceptor());
            });


            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));


        }



    }
}
