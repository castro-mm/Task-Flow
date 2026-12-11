using TaskFlow.Application.Interfaces.Examples;
using TaskFlow.Domain.Entities.Examples;
using TaskFlow.Infrastructure.Data.Examples;

namespace TaskFlow.Infrastructure.Repositories.Examples;

public sealed class TaskSampleRepository(TaskFlowExampleDbContext dbContext)
    : ITaskSampleRepository
{
    public async Task AddAsync(TaskSample task, CancellationToken cancellationToken)
    {
        await dbContext.Tasks.AddAsync(task, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
