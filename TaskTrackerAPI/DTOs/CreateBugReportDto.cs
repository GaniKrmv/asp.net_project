namespace TaskTrackerAPI.DTOs;

using System.ComponentModel.DataAnnotations;

public record CreateBugReportDto(
    [Required(ErrorMessage = "Title is required")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 200 characters")]
    string Title,
    
    [Required(ErrorMessage = "SeverityLevel is required")]
    [RegularExpression("^(Low|Medium|High|Critical)$", ErrorMessage = "SeverityLevel must be Low, Medium, High, or Critical")]
    string SeverityLevel
);
