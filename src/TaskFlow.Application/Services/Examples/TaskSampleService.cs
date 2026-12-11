using TaskFlow.Application.DTOs.Examples;
using TaskFlow.Application.Interfaces.Examples;
using TaskFlow.Domain.Entities.Examples;

namespace TaskFlow.Application.Services.Examples;

public sealed class TaskSampleService(
    ITaskSampleRepository taskRepository,
    ICategorySampleRepository categoryRepository)
{
    public async Task<TaskSampleResponse> CreateAsync(
        CreateTaskSampleRequest request,
        CancellationToken cancellationToken)
    {
        if (request.CategoryId == Guid.Empty)
        {
            throw new ArgumentException("A category is required.", nameof(request));
        }

        if (!await categoryRepository.ExistsAsync(request.CategoryId, cancellationToken))
        {
            throw new CategorySampleNotFoundException(request.CategoryId);
        }

        var task = new TaskSample(Guid.NewGuid(), request.Title, request.CategoryId);
        await taskRepository.AddAsync(task, cancellationToken);

        return new TaskSampleResponse(task.Id, task.Title, task.CategoryId);
    }
}
