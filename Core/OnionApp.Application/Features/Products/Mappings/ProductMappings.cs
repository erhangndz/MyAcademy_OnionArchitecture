using AutoMapper;
using OnionApp.Application.Features.Products.Commands;
using OnionApp.Application.Features.Products.Results;
using OnionApp.Domain.Entities;

namespace OnionApp.Application.Features.Products.Mappings
{
    public class ProductMappings: Profile
    {
        public ProductMappings()
        {
            CreateMap<Product, GetAllProductsQueryResult>();
            CreateMap<CreateProductCommand, Product>();
            CreateMap<Product, GetProductByIdQueryResult>();
            CreateMap<UpdateProductCommand, Product>();
        }
    }
}
