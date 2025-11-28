using AsyncTask.Domain;

namespace AsyncTask.Application.Interfaces;

public interface ITaskRepository
{
    
    Task<TaskEntity?> GetAsync(Guid id);
    Task CreateAsync(TaskEntity task);
    Task UpdateAsync(TaskEntity task);
}