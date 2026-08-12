using MediatR;

namespace CodeDeParfum.Application.Features.Perfumes.Commands.UpdatePerfume;

public class UpdatePerfumeCommand : IRequest<bool>
{

    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Description { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public Guid BrandId { get; set; }
    public List<Guid> TopNoteIds { get; set; } = new List<Guid>();
    public List<Guid> MiddleNoteIds { get; set; } = new List<Guid>();
    public List<Guid> BaseNoteIds { get; set; } = new List<Guid>();
}