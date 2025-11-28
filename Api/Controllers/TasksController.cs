using AsyncTask.Api.DTO;
using AsyncTask.Application.Interfaces;
using AsyncTask.Application.Queue;
using Microsoft.AspNetCore.Mvc;

namespace AsyncTask.Api.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _service;
    private readonly ITaskQueue _queue;

    public TasksController(ITaskService service, ITaskQueue queue)
    {
        _service = service;
        _queue = queue;
    }

    [HttpPost]
    public async Task<IActionResult> CreateTask([FromBody] CreateTaskRequestDto dto)
    {
        if (!Uri.IsWellFormedUriString(dto.Url, UriKind.Absolute))
            return BadRequest("Invalid URL");

        var task = await _service.CreateTaskAsync(dto.Url);

        _queue.Enqueue(task.Id);

        return Ok(TaskMapper.ToDto(task));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetTask(Guid id)
    {
        var task = await _service.GetTaskAsync(id);
        if (task == null)
            return NotFound();

        return Ok(TaskMapper.ToDto(task));
    }
}