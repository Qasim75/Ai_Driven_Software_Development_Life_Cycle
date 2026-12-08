namespace TaskManagement.Api;

public sealed record TaskItem(Guid Id, string Title, bool IsCompleted, DateTimeOffset CreatedAtUtc)
{
    public TaskPriority Priority { get; init; } = TaskPriority.Medium;
}
