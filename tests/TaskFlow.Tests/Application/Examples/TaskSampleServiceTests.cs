using TaskFlow.Application.DTOs.Examples;
using TaskFlow.Application.Interfaces.Examples;
using TaskFlow.Application.Services.Examples;
using TaskFlow.Domain.Entities.Examples;

namespace TaskFlow.Tests.Application.Examples;

public sealed class TaskSampleServiceTests
{
    [Fact]
    public async Task CreateAsync_persists_task_and_returns_response()
    {
        var categoryId = Guid.NewGuid();
        var taskRepository = new InMemoryTaskSampleRepository();
        var categoryRepository = new ExistingCategorySampleRepository(categoryId);
        var service = new TaskSampleService(taskRepository, categoryRepository);

        var response = await service.CreateAsync(
            new CreateTaskSampleRequest("Review API contract", categoryId),
            CancellationToken.None);

        Assert.NotEqual(Guid.Empty, response.Id);
        Assert.Equal("Review API contract", response.Title);
        Assert.Equal(categoryId, response.CategoryId);
        Assert.NotNull(taskRepository.SavedTask);
        Assert.Equal(response.Id, taskRepository.SavedTask.Id);
    }

    [Fact]
    public async Task CreateAsync_rejects_unknown_category()
    {
        var taskRepository = new InMemoryTaskSampleRepository();
        var categoryRepository = new ExistingCategorySampleRepository(Guid.NewGuid());
        var service = new TaskSampleService(taskRepository, categoryRepository);
        var request = new CreateTaskSampleRequest("Review API contract", Guid.NewGuid());

        await Assert.ThrowsAsync<CategorySampleNotFoundException>(
            () => service.CreateAsync(request, CancellationToken.None));

        Assert.Null(taskRepository.SavedTask);
    }

    private sealed class InMemoryTaskSampleRepository : ITaskSampleRepository
    {
        public TaskSample? SavedTask { get; private set; }

        public Task AddAsync(TaskSample task, CancellationToken cancellationToken)
        {
            SavedTask = task;
            return Task.CompletedTask;
        }
    }

    private sealed class ExistingCategorySampleRepository(Guid existingCategoryId)
        : ICategorySampleRepository
    {
        public Task<bool> ExistsAsync(Guid categoryId, CancellationToken cancellationToken) =>
            Task.FromResult(categoryId == existingCategoryId);
    }
}
