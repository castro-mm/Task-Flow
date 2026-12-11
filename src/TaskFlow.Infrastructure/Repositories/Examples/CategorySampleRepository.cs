using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Interfaces.Examples;
using TaskFlow.Infrastructure.Data.Examples;

namespace TaskFlow.Infrastructure.Repositories.Examples;

public sealed class CategorySampleRepository(TaskFlowExampleDbContext dbContext)
    : ICategorySampleRepository
{
    public Task<bool> ExistsAsync(Guid categoryId, CancellationToken cancellationToken) =>
        dbContext.Categories.AnyAsync(
            category => category.Id == categoryId,
            cancellationToken);
}
