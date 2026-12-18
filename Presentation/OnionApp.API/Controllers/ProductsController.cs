using MediatR;
using Microsoft.AspNetCore.Mvc;
using OnionApp.Application.Base;
using OnionApp.Application.Features.Products.Commands;
using OnionApp.Application.Features.Products.Queries;
using OnionApp.Application.Features.Products.Results;

namespace OnionApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(IMediator _mediator) : ControllerBase
    {
      
        [HttpGet]
        public async Task<ActionResult<BaseResult<List<GetAllProductsQueryResult>>>> GetAll()
        {
            var result = await _mediator.Send(new GetAllProductsQuery());
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductCommand command)
        {
            var result = await _mediator.Send(command);
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BaseResult<GetProductByIdQueryResult>>> GetById(int id)
        {
            var result = await _mediator.Send(new GetProductByIdQuery(id));
            return result.IsSuccessful ? Ok(result) : BadRequest(result);

        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateProductCommand command)
        {
            var result = await _mediator.Send(command);
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new RemoveProductCommand(id));
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }
    }
}
