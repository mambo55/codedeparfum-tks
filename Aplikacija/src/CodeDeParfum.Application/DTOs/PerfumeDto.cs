namespace CodeDeParfum.Application.DTOs;

public class PerfumeDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid BrandId { get; set; }
    public string BrandName { get; set; } = string.Empty;
    public int Year { get; set; }

    public string Description { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public List<PerfumeNoteDto> Notes { get; set; } = new List<PerfumeNoteDto>();

    public double AverageRating { get; set; }
}