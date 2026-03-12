namespace TaskTrackerAPI.Services;

using TaskTrackerAPI.Models;

public static class TaskFilterService
{
    public static (List<BugReportTask> HighSeverityBugs, int TotalEstimatedHours) FilterTasks(IEnumerable<BaseTask> tasks)
    {
        var highSeverityBugs = tasks
            .OfType<BugReportTask>()
            .Where(bug => !bug.IsCompleted && bug.SeverityLevel.Equals("High", StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(bug => bug.CreatedAt)
            .ToList();

        var totalEstimatedHours = tasks
            .OfType<FeatureRequestTask>()
            .Where(feature => !feature.IsCompleted)
            .Sum(feature => feature.EstimatedHours);

        return (highSeverityBugs, totalEstimatedHours);
    }
}
