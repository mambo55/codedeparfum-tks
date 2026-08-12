using CodeDeParfum.Domain.Common;

namespace CodeDeParfum.Domain.Entities;

public class PerfumeSuggestion : BaseEntity
{
    public Guid UserId { get; set; }
    
    public string PerfumeName { get; set; } = string.Empty;
    
    public string BrandName { get; set; } = string.Empty;
    
    public string Description { get; set; } = string.Empty;
    
    public int Year { get; set; }

    public string Notes { get; set; } = string.Empty;

    public string ImageUrl { get; set; } = string.Empty;

    public bool? IsApproved { get; set; }
    
    public string ModeratorDescription { get; set; } = string.Empty;
    
    public bool IsProcessed { get; set; } = false;
    
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
}
