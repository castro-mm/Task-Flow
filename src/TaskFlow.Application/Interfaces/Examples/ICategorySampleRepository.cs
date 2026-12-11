namespace TaskFlow.Application.Interfaces.Examples;

public interface ICategorySampleRepository
{
    Task<bool> ExistsAsync(Guid categoryId, CancellationToken cancellationToken);
}
