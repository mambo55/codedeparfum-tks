using MediatR;

namespace CodeDeParfum.Application.Features.Suggestions.Commands.RejectSuggestion;

public class RejectSuggestionCommand : IRequest<bool>
{
    public Guid SuggestionId { get; set; }
}
