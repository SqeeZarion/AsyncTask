namespace AsyncTask.Api.DTO;

public class CreateTaskResponse
{
    public Guid TaskId { get; set; }
    public string Status { get; set; } = null!;
}