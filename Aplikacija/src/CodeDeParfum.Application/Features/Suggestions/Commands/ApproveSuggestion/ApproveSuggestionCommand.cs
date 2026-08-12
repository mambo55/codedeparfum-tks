using MediatR;

namespace CodeDeParfum.Application.Features.Suggestions.Commands.ApproveSuggestion;

public class ApproveSuggestionCommand : IRequest<bool>
{
    public Guid SuggestionId { get; set; }
    public string Description { get; set; } = string.Empty;
}
