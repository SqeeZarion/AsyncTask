namespace AsyncTask.Api.DTO;

public class TaskResultResponse
{
    public Guid TaskId { get; set; }
    public string Status { get; set; } = null!;

    public object? Result { get; set; }
    public string? Error { get; set; }
}