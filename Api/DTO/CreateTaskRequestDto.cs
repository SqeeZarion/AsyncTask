namespace AsyncTask.Api.DTO;

public class CreateTaskRequestDto
{
    public string Url { get; set; } = string.Empty;
}

public class TaskResponseDto
{
    public Guid Id { get; set; }
    public string Url { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int? HttpStatusCode { get; set; }
    public int? Length { get; set; }
    public long? DurationMs { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? ErrorMessage { get; set; }
}