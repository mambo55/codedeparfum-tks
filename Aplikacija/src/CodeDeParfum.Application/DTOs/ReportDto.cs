namespace CodeDeParfum.Application.DTOs;

public class ReportDto
{
    public Guid Id { get; set; }
    public Guid ReviewId { get; set; }
    public Guid ReporterId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string ReviewComment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
