namespace TaskFlow.Domain.Entities.Examples;

public sealed class CategorySample
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;

    private CategorySample()
    {
    }

    public CategorySample(Guid id, string name)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("An identifier is required.", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("A name is required.", nameof(name));
        }

        Id = id;
        Name = name.Trim();
    }
}
