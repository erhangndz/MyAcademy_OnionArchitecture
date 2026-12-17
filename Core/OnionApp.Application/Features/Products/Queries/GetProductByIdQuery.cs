using MediatR;
using OnionApp.Application.Base;
using OnionApp.Application.Features.Products.Results;

namespace OnionApp.Application.Features.Products.Queries
{
    public record GetProductByIdQuery(int Id) : IRequest<BaseResult<GetProductByIdQueryResult>>
    {
       
    }
}
