using MediatR;

namespace CodeDeParfum.Application.Features.Suggestions.Commands.CreatePerfumeFromSuggestion;

public class CreatePerfumeFromSuggestionCommand : IRequest<bool>
{
    public Guid SuggestionId { get; set; }
    public Guid BrandId { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public List<Guid> TopNoteIds { get; set; } = new List<Guid>();
    public List<Guid> MiddleNoteIds { get; set; } = new List<Guid>();
    public List<Guid> BaseNoteIds { get; set; } = new List<Guid>();
}
