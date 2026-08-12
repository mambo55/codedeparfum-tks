using CodeDeParfum.Domain.Common;
using CodeDeParfum.Domain.Enums;

namespace CodeDeParfum.Domain.Entities;

public class Note : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public ICollection<PerfumeNote> PerfumeNotes { get; set; } = new List<PerfumeNote>();
}