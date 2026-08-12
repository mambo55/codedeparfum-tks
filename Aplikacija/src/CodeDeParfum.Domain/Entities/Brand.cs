using CodeDeParfum.Domain.Common;

namespace CodeDeParfum.Domain.Entities;

public class Brand : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public ICollection<Perfume> Perfumes { get; set; } = new List<Perfume>();
}