using TaskManagement.Api;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<InMemoryTaskStore>();

var app = builder.Build();

app.MapGet("/tasks", (InMemoryTaskStore store) => Results.Ok(store.GetAll()));

app.MapPost("/tasks", (CreateTaskRequest request, InMemoryTaskStore store) =>
{
    if (string.IsNullOrWhiteSpace(request.Title))
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["title"] = ["Title is required."]
        });
    }

    if (!TaskPriorityParser.TryParse(request.Priority, out var priority))
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["priority"] = ["Priority must be Low, Medium, or High."]
        });
    }

    var task = store.Create(request.Title.Trim(), priority);
    return Results.Created($"/tasks/{task.Id}", task);
});

app.MapPatch("/tasks/{id:guid}/complete", (Guid id, InMemoryTaskStore store) =>
{
    return store.TryComplete(id, out var task) ? Results.Ok(task) : Results.NotFound();
});

app.Run();

public sealed record CreateTaskRequest(string Title)
{
    public string? Priority { get; init; }
}
