using System.Threading.Channels;
namespace AsyncTask.Application.Queue;

public class TaskQueue : ITaskQueue
{
    private readonly Channel<Guid> _channel;

    //creation queue via constructor
    public TaskQueue()
    {
        _channel = Channel.CreateUnbounded<Guid>();
    }

    // add task to queue
    public void Enqueue(Guid taskId)
    {
        _channel.Writer.TryWrite(taskId);
    }

    // worker takes task
    public async ValueTask<Guid> DequeueAsync(CancellationToken token)
    {
        return await _channel.Reader.ReadAsync(token);
    }
}