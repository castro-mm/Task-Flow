namespace TaskFlow.Application.Services.Examples;

public sealed class CategorySampleNotFoundException(Guid categoryId)
    : Exception($"Category '{categoryId}' was not found.")
{
    public Guid CategoryId { get; } = categoryId;
}
