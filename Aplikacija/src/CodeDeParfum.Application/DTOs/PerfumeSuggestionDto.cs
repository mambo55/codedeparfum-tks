namespace CodeDeParfum.Application.DTOs;

public class PerfumeSuggestionDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string PerfumeName { get; set; } = string.Empty;
    public string BrandName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Notes { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string ModeratorDescription { get; set; } = string.Empty;
    public DateTime SubmittedAt { get; set; }
}
