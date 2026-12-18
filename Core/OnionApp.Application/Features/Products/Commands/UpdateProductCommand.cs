using MediatR;
using OnionApp.Application.Base;

namespace OnionApp.Application.Features.Products.Commands
{
    public class UpdateProductCommand : IRequest<BaseResult<object>>
    {
        public int Id { get; init; }
        public string Name { get; init; }
        public string Description { get; init; }
        public int Stock { get; init; }
        public decimal Price { get; init; }
        public int CategoryId { get; init; }
    }
}
