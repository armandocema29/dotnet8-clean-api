using System.ComponentModel.DataAnnotations;
using TaskTracker.Api.Domain;

namespace TaskTracker.Api.Contracts;

public record CreateTaskRequest(
    [Required, StringLength(120, MinimumLength = 3)] string Title,
    [StringLength(1000)] string? Description);

public record UpdateStatusRequest([EnumDataType(typeof(WorkStatus))] WorkStatus Status);

public record TaskResponse(
    int Id,
    string Title,
    string? Description,
    WorkStatus Status,
    DateTime CreatedAtUtc,
    DateTime? CompletedAtUtc)
{
    public static TaskResponse From(TaskItem task) => new(
        task.Id, task.Title, task.Description, task.Status, task.CreatedAtUtc, task.CompletedAtUtc);
}
