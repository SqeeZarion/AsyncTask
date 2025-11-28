using System.Diagnostics;
using AsyncTask.Application.Interfaces;
using AsyncTask.Application.Queue;
using AsyncTask.Domain;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TaskStatus = AsyncTask.Domain.TaskStatus;

namespace AsyncTask.BackgroundWorkers;

public class TaskWorker : BackgroundService
{
    private readonly ITaskQueue _queue;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<TaskWorker> _logger;
    private readonly HttpClient _http;

    public TaskWorker(
        ITaskQueue queue,
        IServiceScopeFactory scopeFactory,
        ILogger<TaskWorker> logger)
    {
        _queue = queue;
        _scopeFactory = scopeFactory;
        _logger = logger;
        _http = new HttpClient();
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("TaskWorker started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var taskId = await _queue.DequeueAsync(stoppingToken);

                using var scope = _scopeFactory.CreateScope();
                var repo = scope.ServiceProvider.GetRequiredService<ITaskRepository>();

                var entity = await repo.GetAsync(taskId);
                if (entity == null)
                    continue;

                entity.Status = TaskStatus.Running;
                await repo.UpdateAsync(entity);

                var stopwatch = Stopwatch.StartNew();

                try
                {
                    var response = await _http.GetAsync(entity.Url, stoppingToken);
                    var content = await response.Content.ReadAsByteArrayAsync(stoppingToken);

                    stopwatch.Stop();

                    entity.HttpStatusCode = (int)response.StatusCode;
                    entity.Length = content.Length;
                    entity.DurationMs = stopwatch.ElapsedMilliseconds;
                    entity.CompletedAt = DateTime.UtcNow;
                    entity.Status = TaskStatus.Completed;
                }
                catch (Exception ex)
                {
                    stopwatch.Stop();

                    entity.Status = TaskStatus.Failed;
                    entity.ErrorMessage = ex.Message;
                }

                await repo.UpdateAsync(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in TaskWorker loop");
            }
        }
    }
}
