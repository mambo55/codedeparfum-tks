namespace CodeDeParfum.Application.DTOs;

public class CollectionItemDto
{
    public Guid PerfumeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string BrandName { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}
