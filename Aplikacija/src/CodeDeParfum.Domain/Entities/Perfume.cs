using CodeDeParfum.Domain.Common;

namespace CodeDeParfum.Domain.Entities;

public class Perfume : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Description { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;

    public Guid BrandId { get; set; }
    public Brand Brand { get; set; } = null!; 

    public ICollection<PerfumeNote> PerfumeNotes { get; set; } = new List<PerfumeNote>();

    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}