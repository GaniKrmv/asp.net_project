namespace TaskTrackerAPI.DTOs;

public record TaskFilterResultDto(
    List<TaskResponseDto> HighSeverityBugs,
    int TotalEstimatedHours
);
