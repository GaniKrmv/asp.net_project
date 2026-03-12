namespace TaskTrackerAPI.Controllers;

using Microsoft.AspNetCore.Mvc;
using TaskTrackerAPI.DTOs;
using TaskTrackerAPI.Models;
using TaskTrackerAPI.Repositories;
using TaskTrackerAPI.Services;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TasksController : ControllerBase
{
    private readonly ITaskRepository _taskRepository;
    private readonly ILogger<TasksController> _logger;

    public TasksController(ITaskRepository taskRepository, ILogger<TasksController> logger)
    {
        _taskRepository = taskRepository;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TaskResponseDto>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<TaskResponseDto>> GetAllTasks()
    {
        var tasks = _taskRepository.GetAll();
        var response = tasks.Select(MapToDto);
        return Ok(response);
    }

    [HttpPost("bug")]
    [ProducesResponseType(typeof(TaskResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<TaskResponseDto> CreateBugReport([FromBody] CreateBugReportDto dto)
    {
        var bugTask = new BugReportTask(dto.Title, dto.SeverityLevel);
        
        bugTask.OnTaskCompleted += task =>
        {
            _logger.LogInformation("Bug task {TaskId} with title '{Title}' has been completed at {CompletedAt}",
                task.Id, task.Title, DateTime.UtcNow);
        };

        _taskRepository.Add(bugTask);
        return CreatedAtAction(nameof(GetAllTasks), new { id = bugTask.Id }, MapToDto(bugTask));
    }

    [HttpPost("feature")]
    [ProducesResponseType(typeof(TaskResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<TaskResponseDto> CreateFeatureRequest([FromBody] CreateFeatureRequestDto dto)
    {
        var featureTask = new FeatureRequestTask(dto.Title, dto.EstimatedHours);
        
        featureTask.OnTaskCompleted += task =>
        {
            _logger.LogInformation("Feature task {TaskId} with title '{Title}' has been completed at {CompletedAt}",
                task.Id, task.Title, DateTime.UtcNow);
        };

        _taskRepository.Add(featureTask);
        return CreatedAtAction(nameof(GetAllTasks), new { id = featureTask.Id }, MapToDto(featureTask));
    }

    [HttpGet("filter")]
    [ProducesResponseType(typeof(TaskFilterResultDto), StatusCodes.Status200OK)]
    public ActionResult<TaskFilterResultDto> GetFilteredTasks()
    {
        var tasks = _taskRepository.GetAll();
        var (highSeverityBugs, totalEstimatedHours) = TaskFilterService.FilterTasks(tasks);
        
        var result = new TaskFilterResultDto(
            highSeverityBugs.Select(MapToDto).ToList(),
            totalEstimatedHours
        );

        return Ok(result);
    }

    [HttpPut("{id}/complete")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult CompleteTask(Guid id)
    {
        var task = _taskRepository.GetById(id);
        
        if (task is null)
            return NotFound(new { message = $"Task with ID {id} not found" });

        if (task.IsCompleted)
            return BadRequest(new { message = "Task is already completed" });

        task.CompleteTask();
        _taskRepository.Update(task);

        return Ok(new { message = "Task completed successfully", taskId = id });
    }

    private static TaskResponseDto MapToDto(BaseTask task) => task switch
    {
        BugReportTask bug => new TaskResponseDto(
            bug.Id, bug.Title, bug.CreatedAt, bug.IsCompleted, "BugReport", bug.SeverityLevel, null),
        FeatureRequestTask feature => new TaskResponseDto(
            feature.Id, feature.Title, feature.CreatedAt, feature.IsCompleted, "FeatureRequest", null, feature.EstimatedHours),
        _ => new TaskResponseDto(
            task.Id, task.Title, task.CreatedAt, task.IsCompleted, "Unknown", null, null)
    };
}
