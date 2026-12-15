namespace OnionApp.Application.Features.Categories.Results;

public class GetCategoryByIdQueryResult
{
    public int Id { get; init; }
    public string CategoryName { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}

