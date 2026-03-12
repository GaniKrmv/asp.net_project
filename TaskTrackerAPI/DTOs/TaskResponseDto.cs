namespace TaskTrackerAPI.DTOs;

public record TaskResponseDto(
    Guid Id,
    string Title,
    DateTime CreatedAt,
    bool IsCompleted,
    string TaskType,
    string? SeverityLevel = null,
    int? EstimatedHours = null
);
