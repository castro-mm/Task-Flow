using TaskFlow.Domain.Entities.Examples;

namespace TaskFlow.Application.Interfaces.Examples;

public interface ITaskSampleRepository
{
    Task AddAsync(TaskSample task, CancellationToken cancellationToken);
}
