namespace TaskTrackerAPI.DTOs;

using System.ComponentModel.DataAnnotations;

public record CreateFeatureRequestDto(
    [Required(ErrorMessage = "Title is required")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 200 characters")]
    string Title,
    
    [Range(1, 1000, ErrorMessage = "EstimatedHours must be between 1 and 1000")]
    int EstimatedHours
);
