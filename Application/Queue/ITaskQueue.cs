namespace AsyncTask.Application.Queue;

public interface ITaskQueue
{
    void Enqueue(Guid taskId);
    ValueTask<Guid> DequeueAsync(CancellationToken token);
}