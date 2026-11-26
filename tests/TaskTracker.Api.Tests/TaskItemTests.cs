using TaskTracker.Api.Domain;

namespace TaskTracker.Api.Tests;

public class TaskItemTests
{
    private static readonly DateTime Now = new(2026, 1, 15, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Create_TrimsTitleAndStartsAsTodo()
    {
        var task = TaskItem.Create("  Write docs  ", "  ", Now);

        Assert.Equal("Write docs", task.Title);
        Assert.Null(task.Description);
        Assert.Equal(WorkStatus.Todo, task.Status);
        Assert.Equal(Now, task.CreatedAtUtc);
    }

    [Fact]
    public void Create_WithBlankTitle_Throws()
    {
        Assert.Throws<DomainException>(() => TaskItem.Create("   ", null, Now));
    }

    [Fact]
    public void ChangeStatus_ToDone_SetsCompletionTime()
    {
        var task = TaskItem.Create("Ship release", null, Now);

        task.ChangeStatus(WorkStatus.Done, Now.AddHours(2));

        Assert.Equal(WorkStatus.Done, task.Status);
        Assert.Equal(Now.AddHours(2), task.CompletedAtUtc);
    }

    [Fact]
    public void ChangeStatus_ReopenFromDone_ClearsCompletionTime()
    {
        var task = TaskItem.Create("Ship release", null, Now);
        task.ChangeStatus(WorkStatus.Done, Now.AddHours(1));

        task.ChangeStatus(WorkStatus.InProgress, Now.AddHours(2));

        Assert.Equal(WorkStatus.InProgress, task.Status);
        Assert.Null(task.CompletedAtUtc);
    }

    [Fact]
    public void ChangeStatus_FromDoneBackToTodo_IsRejected()
    {
        var task = TaskItem.Create("Ship release", null, Now);
        task.ChangeStatus(WorkStatus.Done, Now.AddHours(1));

        Assert.Throws<DomainException>(() => task.ChangeStatus(WorkStatus.Todo, Now.AddHours(2)));
    }
}
