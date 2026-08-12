using CodeDeParfum.Domain.Common;
using CodeDeParfum.Domain.Enums;

namespace CodeDeParfum.Domain.Entities;

public class Collection : BaseEntity
{
    
    public Guid UserId { get; set; }

    public Guid PerfumeId { get; set; }
    public Perfume Perfume { get; set; } = null!;

    public CollectionStatus Status { get; set; }
}