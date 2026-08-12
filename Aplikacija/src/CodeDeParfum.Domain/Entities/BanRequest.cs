using CodeDeParfum.Domain.Common;

namespace CodeDeParfum.Domain.Entities;

public class BanRequest : BaseEntity
{
    public Guid UserId { get; set; }

    public Guid ModeratorId { get; set; }

    public string Reason { get; set; } = string.Empty;

    public bool IsResolved { get; set; } = false;


}
