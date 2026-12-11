namespace TaskFlow.Domain.Entities.Examples;

public sealed class TaskSample
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public Guid CategoryId { get; private set; }
    public CategorySample? Category { get; private set; }

    private TaskSample()
    {
    }

    public TaskSample(Guid id, string title, Guid categoryId)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("An identifier is required.", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("A title is required.", nameof(title));
        }

        if (categoryId == Guid.Empty)
        {
            throw new ArgumentException("A category is required.", nameof(categoryId));
        }

        Id = id;
        Title = title.Trim();
        CategoryId = categoryId;
    }
}
