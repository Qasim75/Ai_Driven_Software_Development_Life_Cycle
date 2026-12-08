using TaskManagement.Api;
using System.Text.Json;

namespace TaskManagement.Api.Tests;

public sealed class InMemoryTaskStoreTests
{
    [Fact]
    public void Create_AddsAnIncompleteTaskToTheList()
    {
        var store = new InMemoryTaskStore();

        var created = store.Create("Write tests");

        var tasks = Assert.Single(store.GetAll());
        Assert.Equal(created.Id, tasks.Id);
        Assert.Equal("Write tests", tasks.Title);
        Assert.False(tasks.IsCompleted);
        Assert.Equal(TaskPriority.Medium, tasks.Priority);
    }

    [Theory]
    [InlineData("Low", TaskPriority.Low)]
    [InlineData("medium", TaskPriority.Medium)]
    [InlineData("HIGH", TaskPriority.High)]
    public void TryParse_AcceptsPrioritiesCaseInsensitivelyAndReturnsCanonicalValue(
        string value,
        TaskPriority expected)
    {
        var parsed = TaskPriorityParser.TryParse(value, out var priority);

        Assert.True(parsed);
        Assert.Equal(expected, priority);
    }

    [Fact]
    public void TryParse_DefaultsNullPriorityToMedium()
    {
        var parsed = TaskPriorityParser.TryParse(null, out var priority);

        Assert.True(parsed);
        Assert.Equal(TaskPriority.Medium, priority);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("urgent")]
    [InlineData("0")]
    public void TryParse_RejectsBlankOrUnsupportedPriorities(string value)
    {
        var parsed = TaskPriorityParser.TryParse(value, out _);

        Assert.False(parsed);
    }

    [Fact]
    public void CreateTaskRequest_WithoutPriorityRemainsCompatible()
    {
        var request = new CreateTaskRequest("Legacy task");
        var store = new InMemoryTaskStore();

        var parsed = TaskPriorityParser.TryParse(request.Priority, out var priority);
        var task = store.Create(request.Title, priority);

        Assert.True(parsed);
        Assert.Equal(TaskPriority.Medium, task.Priority);
    }

    [Fact]
    public void TryComplete_MarksAnExistingTaskComplete()
    {
        var store = new InMemoryTaskStore();
        var created = store.Create("Finish API", TaskPriority.High);

        var found = store.TryComplete(created.Id, out var completed);

        Assert.True(found);
        Assert.NotNull(completed);
        Assert.True(completed.IsCompleted);
        Assert.Equal(TaskPriority.High, completed.Priority);
        Assert.True(Assert.Single(store.GetAll()).IsCompleted);
    }

    [Fact]
    public void TryComplete_ReturnsFalseForUnknownTask()
    {
        var store = new InMemoryTaskStore();

        var found = store.TryComplete(Guid.NewGuid(), out var task);

        Assert.False(found);
        Assert.Null(task);
    }

    [Fact]
    public void TaskItem_LegacyConstructorDefaultsPriorityAndSerializesCanonicalValue()
    {
        var task = new TaskItem(Guid.NewGuid(), "Legacy task", false, DateTimeOffset.UtcNow);

        Assert.Equal(TaskPriority.Medium, task.Priority);
        Assert.Contains("\"Priority\":\"Medium\"", JsonSerializer.Serialize(task));
    }
}
