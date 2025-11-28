using AsyncTask.Api.DTO;
using AsyncTask.Domain;

namespace AsyncTask.Api.DTO;

public static class TaskMapper
{
    public static TaskResponseDto ToDto(TaskEntity entity)
    {
        return new TaskResponseDto
        {
            Id = entity.Id,
            Url = entity.Url,
            Status = entity.Status.ToString(),
            HttpStatusCode = entity.HttpStatusCode,
            Length = entity.Length,
            DurationMs = entity.DurationMs,
            CompletedAt = entity.CompletedAt,
            ErrorMessage = entity.ErrorMessage
        };
    }
}