using CodeDeParfum.Domain.Common;

namespace CodeDeParfum.Domain.Entities;

public class Review : BaseEntity
{

    public int Rating { get; set; }
    
    public string Comment { get; set; } = string.Empty;

    public Guid PerfumeId { get; set; }
    public Perfume Perfume { get; set; } = null!;

    public Guid UserId { get; set; }
}