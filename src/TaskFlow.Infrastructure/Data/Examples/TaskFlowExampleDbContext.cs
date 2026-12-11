using Microsoft.EntityFrameworkCore;
using TaskFlow.Domain.Entities.Examples;

namespace TaskFlow.Infrastructure.Data.Examples;

public sealed class TaskFlowExampleDbContext(
    DbContextOptions<TaskFlowExampleDbContext> options) : DbContext(options)
{
    public DbSet<TaskSample> Tasks => Set<TaskSample>();
    public DbSet<CategorySample> Categories => Set<CategorySample>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CategorySample>(entity =>
        {
            entity.ToTable("ExampleCategories");
            entity.HasKey(category => category.Id);
            entity.Property(category => category.Name).IsRequired();
        });

        modelBuilder.Entity<TaskSample>(entity =>
        {
            entity.ToTable("ExampleTasks");
            entity.HasKey(task => task.Id);
            entity.Property(task => task.Title).IsRequired();
            entity.HasOne(task => task.Category)
                .WithMany()
                .HasForeignKey(task => task.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
