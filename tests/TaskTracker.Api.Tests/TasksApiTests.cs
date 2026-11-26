using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using TaskTracker.Api.Contracts;
using TaskTracker.Api.Domain;

namespace TaskTracker.Api.Tests;

public class TasksApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    // The API serializes enums as strings, so the test client must do the same.
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _client = factory.CreateClient();

    private async Task<TaskResponse> CreateTaskAsync(string title)
    {
        var response = await _client.PostAsJsonAsync("/api/tasks", new CreateTaskRequest(title, null), Json);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<TaskResponse>(Json))!;
    }

    private Task<HttpResponseMessage> SetStatusAsync(int id, WorkStatus status)
        => _client.PatchAsJsonAsync($"/api/tasks/{id}/status", new UpdateStatusRequest(status), Json);

    [Fact]
    public async Task Post_ValidTask_Returns201WithLocation()
    {
        var response = await _client.PostAsJsonAsync("/api/tasks", new CreateTaskRequest("Plan sprint", "Q1"), Json);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
    }

    [Fact]
    public async Task Post_ShortTitle_Returns400()
    {
        var response = await _client.PostAsJsonAsync("/api/tasks", new CreateTaskRequest("ab", null), Json);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_UnknownId_Returns404()
    {
        var response = await _client.GetAsync("/api/tasks/99999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Patch_Status_UpdatesTask()
    {
        var task = await CreateTaskAsync("Review pull request");

        var response = await SetStatusAsync(task.Id, WorkStatus.Done);
        var updated = await response.Content.ReadFromJsonAsync<TaskResponse>(Json);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(WorkStatus.Done, updated!.Status);
        Assert.NotNull(updated.CompletedAtUtc);
    }

    [Fact]
    public async Task Patch_DoneBackToTodo_Returns409ProblemDetails()
    {
        var task = await CreateTaskAsync("Deploy to QA");
        await SetStatusAsync(task.Id, WorkStatus.Done);

        var response = await SetStatusAsync(task.Id, WorkStatus.Todo);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task List_FiltersByStatus()
    {
        var todo = await CreateTaskAsync("Stays todo");
        var done = await CreateTaskAsync("Gets done");
        await SetStatusAsync(done.Id, WorkStatus.Done);

        var doneList = await _client.GetFromJsonAsync<List<TaskResponse>>("/api/tasks?status=Done", Json);

        Assert.Contains(doneList!, t => t.Id == done.Id);
        Assert.DoesNotContain(doneList!, t => t.Id == todo.Id);
    }

    [Fact]
    public async Task Delete_ExistingTask_Returns204ThenNotFound()
    {
        var task = await CreateTaskAsync("Temporary task");

        var first = await _client.DeleteAsync($"/api/tasks/{task.Id}");
        var second = await _client.DeleteAsync($"/api/tasks/{task.Id}");

        Assert.Equal(HttpStatusCode.NoContent, first.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, second.StatusCode);
    }

    [Fact]
    public async Task Health_ReturnsOk()
    {
        var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
