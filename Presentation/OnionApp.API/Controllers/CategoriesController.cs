using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnionApp.Application.Features.Categories.Commands;
using OnionApp.Application.Features.Categories.Handlers;

namespace OnionApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController(GetAllCategoriesQueryHandler _getAllCategoriesQueryHandler,
                                      CreateCategoryCommandHandler _createCategoryCommandHandler) : ControllerBase
    {

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _getAllCategoriesQueryHandler.Handle();
           
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryCommand command)
        {
            var result = await _createCategoryCommandHandler.Handle(command);

            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }
    }
}
