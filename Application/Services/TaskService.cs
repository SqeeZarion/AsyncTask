using AsyncTask.Application.Interfaces;
using AsyncTask.Domain;
using TaskStatus = AsyncTask.Domain.TaskStatus;

namespace AsyncTask.Application.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _repo;

    public TaskService(ITaskRepository repo)
    {
        _repo = repo;
    }

    public async Task<TaskEntity> CreateTaskAsync(string url)
    {
        var task = new TaskEntity
        {
            Id = Guid.NewGuid(),
            Url = url,
            Status = TaskStatus.Pending
        };

        await _repo.CreateAsync(task);

        return task;
    }

    public Task<TaskEntity?> GetTaskAsync(Guid id)
    {
        return _repo.GetAsync(id);
    }
}