using MediatR;
using OnionApp.Application.Base;

namespace OnionApp.Application.Features.Products.Commands;

public record RemoveProductCommand(int Id): IRequest<BaseResult<object>>;

