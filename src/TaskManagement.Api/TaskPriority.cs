using System.Text.Json.Serialization;

namespace TaskManagement.Api;

[JsonConverter(typeof(JsonStringEnumConverter<TaskPriority>))]
public enum TaskPriority
{
    Low,
    Medium,
    High
}

public static class TaskPriorityParser
{
    public static bool TryParse(string? value, out TaskPriority priority)
    {
        priority = TaskPriority.Medium;
        if (value is null)
        {
            return true;
        }

        switch (value.Trim().ToUpperInvariant())
        {
            case "LOW":
                priority = TaskPriority.Low;
                return true;
            case "MEDIUM":
                priority = TaskPriority.Medium;
                return true;
            case "HIGH":
                priority = TaskPriority.High;
                return true;
            default:
                return false;
        }
    }
}
