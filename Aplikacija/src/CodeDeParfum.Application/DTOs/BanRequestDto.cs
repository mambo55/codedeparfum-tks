namespace CodeDeParfum.Application.DTOs;

public class BanRequestDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid ModeratorId { get; set; }
    public string UserEmail { get; set; } = string.Empty;
    public string ModeratorEmail { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
