using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnionApp.Application.Features.Categories.Handlers;

namespace OnionApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController(GetAllCategoriesQueryHandler _getAllCategoriesQueryHandler) : ControllerBase
    {

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _getAllCategoriesQueryHandler.Handle();
           
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }
    }
}
