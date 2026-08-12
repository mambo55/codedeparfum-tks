namespace CodeDeParfum.Application.DTOs;

public class ReviewDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    
    public int Rating { get; set; }
    
    public string Comment { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; }

    public string UserName { get; set; } = string.Empty; 
    public bool IsStaff { get; set; }
}