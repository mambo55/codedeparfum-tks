using CodeDeParfum.Domain.Common;

namespace CodeDeParfum.Domain.Entities;

public class ReviewReport : BaseEntity
{
    public Guid ReviewId { get; set; }
    public Review Review { get; set; } = null!;

    public Guid ReporterId { get; set; }

    public string Reason { get; set; } = string.Empty;
    public bool IsResolved { get; set; } = false;
}
