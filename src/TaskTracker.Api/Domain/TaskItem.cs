namespace TaskTracker.Api.Domain;

public enum WorkStatus
{
    Todo = 0,
    InProgress = 1,
    Done = 2
}

public class DomainException(string message) : Exception(message);

public class TaskItem
{
    public int Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public WorkStatus Status { get; private set; } = WorkStatus.Todo;
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? CompletedAtUtc { get; private set; }

    // Required by EF Core.
    private TaskItem() { }

    public static TaskItem Create(string title, string? description, DateTime nowUtc)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("A task needs a title.");

        return new TaskItem
        {
            Title = title.Trim(),
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            CreatedAtUtc = nowUtc
        };
    }

    /// <summary>
    /// Business rule: a completed task can be reopened only as InProgress,
    /// never sent back to Todo. Completion time is tracked automatically.
    /// </summary>
    public void ChangeStatus(WorkStatus next, DateTime nowUtc)
    {
        if (Status == next) return;

        if (Status == WorkStatus.Done && next == WorkStatus.Todo)
            throw new DomainException("A completed task can only be reopened as InProgress.");

        Status = next;
        CompletedAtUtc = next == WorkStatus.Done ? nowUtc : null;
    }
}
