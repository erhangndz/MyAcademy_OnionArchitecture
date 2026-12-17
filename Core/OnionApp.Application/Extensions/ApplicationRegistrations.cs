using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;
using OnionApp.Application.Features.Categories.Handlers;

namespace OnionApp.Application.Extensions
{
    public static class ApplicationRegistrations
    {

        public static void AddApplication(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(ApplicationAssembly).Assembly);

            services.AddFluentValidationAutoValidation()
                    .AddValidatorsFromAssemblyContaining<ApplicationAssembly>();

            services.AddMediatR(config =>
            {
                config.RegisterServicesFromAssemblyContaining<ApplicationAssembly>();

            });


            services.AddScoped<GetAllCategoriesQueryHandler>();
            services.AddScoped<CreateCategoryCommandHandler>();
            services.AddScoped<GetCategoryByIdQueryHandler>();
            services.AddScoped<UpdateCategoryCommandHandler>();
            services.AddScoped<RemoveCategoryCommandHandler>();
        }


    }
}
