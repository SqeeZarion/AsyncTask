using AsyncTask.Application.Interfaces;
using AsyncTask.Domain;
using Microsoft.EntityFrameworkCore;

namespace AsyncTask.Infrastructure.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly TaskDbContext _db;

    public TaskRepository(TaskDbContext db)
    {
        _db = db;
    }

    public async Task<TaskEntity?> GetAsync(Guid id)
    {
        return await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task CreateAsync(TaskEntity task)
    {
        await _db.Tasks.AddAsync(task);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(TaskEntity task)
    {
        _db.Tasks.Update(task);
        await _db.SaveChangesAsync();
    }
}