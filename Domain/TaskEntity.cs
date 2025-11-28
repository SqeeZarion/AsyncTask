using System.ComponentModel.DataAnnotations;

namespace AsyncTask.Domain;

public class TaskEntity
{
    [Key]
    public Guid Id { get; set; }

    public string Url { get; set; } = null!;

    public TaskStatus Status { get; set; }

    public int? HttpStatusCode { get; set; }

    public int? Length { get; set; }

    public long? DurationMs { get; set; }

    public DateTime? CompletedAt { get; set; }

    public string? ErrorMessage { get; set; }
}