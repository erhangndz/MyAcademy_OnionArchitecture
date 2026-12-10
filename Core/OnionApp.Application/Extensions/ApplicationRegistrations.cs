using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;

namespace OnionApp.Application.Extensions
{
    public static class ApplicationRegistrations
    {

        public static void AddApplication(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(ApplicationAssembly).Assembly);

            services.AddFluentValidationAutoValidation()
                    .AddValidatorsFromAssemblyContaining<ApplicationAssembly>();
        }


    }
}
