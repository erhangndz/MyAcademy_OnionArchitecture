using OnionApp.Application.Features.Categories.Results;

namespace OnionApp.Application.Features.Products.Results
{
    public class GetAllProductsQueryResult
    {
        public int Id { get; init; }
        public string Name { get; init; }
        public string Description { get; init; }
        public int Stock { get; init; }
        public decimal Price { get;  init; }
        public int CategoryId { get; init; }
        public GetAllCategoriesQueryResult Category { get; init; }
    }
}
