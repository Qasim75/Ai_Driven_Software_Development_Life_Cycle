namespace TaskManagement.Api;

public sealed class InMemoryTaskStore
{
    private readonly object _lock = new();
    private readonly List<TaskItem> _tasks = [];

    public TaskItem Create(string title) => Create(title, TaskPriority.Medium);

    public TaskItem Create(string title, TaskPriority priority)
    {
        var task = new TaskItem(Guid.NewGuid(), title, false, DateTimeOffset.UtcNow)
        {
            Priority = priority
        };

        lock (_lock)
        {
            _tasks.Add(task);
        }

        return task;
    }

    public IReadOnlyList<TaskItem> GetAll()
    {
        lock (_lock)
        {
            return _tasks.ToArray();
        }
    }

    public bool TryComplete(Guid id, out TaskItem? task)
    {
        lock (_lock)
        {
            var index = _tasks.FindIndex(existing => existing.Id == id);
            if (index < 0)
            {
                task = null;
                return false;
            }

            task = _tasks[index] with { IsCompleted = true };
            _tasks[index] = task;
            return true;
        }
    }
}
