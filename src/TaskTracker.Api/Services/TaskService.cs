using Microsoft.EntityFrameworkCore;
using TaskTracker.Api.Contracts;
using TaskTracker.Api.Data;
using TaskTracker.Api.Domain;

namespace TaskTracker.Api.Services;

public interface ITaskService
{
    Task<TaskResponse> CreateAsync(CreateTaskRequest request, CancellationToken ct);
    Task<IReadOnlyList<TaskResponse>> ListAsync(WorkStatus? status, CancellationToken ct);
    Task<TaskResponse?> GetAsync(int id, CancellationToken ct);
    Task<TaskResponse?> UpdateStatusAsync(int id, WorkStatus status, CancellationToken ct);
    Task<bool> DeleteAsync(int id, CancellationToken ct);
}

public class TaskService(AppDbContext db, TimeProvider clock) : ITaskService
{
    public async Task<TaskResponse> CreateAsync(CreateTaskRequest request, CancellationToken ct)
    {
        var task = TaskItem.Create(request.Title, request.Description, clock.GetUtcNow().UtcDateTime);
        db.Tasks.Add(task);
        await db.SaveChangesAsync(ct);
        return TaskResponse.From(task);
    }

    public async Task<IReadOnlyList<TaskResponse>> ListAsync(WorkStatus? status, CancellationToken ct)
    {
        var query = db.Tasks.AsNoTracking();
        if (status is not null)
            query = query.Where(t => t.Status == status);

        var items = await query.OrderBy(t => t.Id).ToListAsync(ct);
        return items.Select(TaskResponse.From).ToList();
    }

    public async Task<TaskResponse?> GetAsync(int id, CancellationToken ct)
    {
        var task = await db.Tasks.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, ct);
        return task is null ? null : TaskResponse.From(task);
    }

    public async Task<TaskResponse?> UpdateStatusAsync(int id, WorkStatus status, CancellationToken ct)
    {
        var task = await db.Tasks.FirstOrDefaultAsync(t => t.Id == id, ct);
        if (task is null) return null;

        task.ChangeStatus(status, clock.GetUtcNow().UtcDateTime);
        await db.SaveChangesAsync(ct);
        return TaskResponse.From(task);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        var task = await db.Tasks.FirstOrDefaultAsync(t => t.Id == id, ct);
        if (task is null) return false;

        db.Tasks.Remove(task);
        await db.SaveChangesAsync(ct);
        return true;
    }
}
