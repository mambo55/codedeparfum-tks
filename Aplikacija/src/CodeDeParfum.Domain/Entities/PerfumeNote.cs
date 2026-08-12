namespace CodeDeParfum.Domain.Entities;

public class PerfumeNote
{
    public Guid PerfumeId { get; set; }
    public Perfume Perfume { get; set; } = null!;

    public Guid NoteId { get; set; }
    public Note Note { get; set; } = null!;

    public CodeDeParfum.Domain.Enums.NoteCategory Category { get; set; }
}