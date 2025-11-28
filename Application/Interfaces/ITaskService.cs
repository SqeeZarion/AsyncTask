using AsyncTask.Domain;

namespace AsyncTask.Application.Interfaces;

public interface ITaskService
{
    Task<TaskEntity> CreateTaskAsync(string url);
    Task<TaskEntity?> GetTaskAsync(Guid id);
}