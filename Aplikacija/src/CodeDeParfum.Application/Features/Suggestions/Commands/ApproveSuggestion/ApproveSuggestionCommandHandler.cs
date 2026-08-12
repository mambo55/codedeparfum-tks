using CodeDeParfum.Domain.Interfaces;
using MediatR;

namespace CodeDeParfum.Application.Features.Suggestions.Commands.ApproveSuggestion;

public class ApproveSuggestionCommandHandler : IRequestHandler<ApproveSuggestionCommand, bool>
{
    private readonly IPerfumeSuggestionRepository _suggestionRepository;

    public ApproveSuggestionCommandHandler(IPerfumeSuggestionRepository suggestionRepository)
    {
        _suggestionRepository = suggestionRepository;
    }

    public async Task<bool> Handle(ApproveSuggestionCommand request, CancellationToken cancellationToken)
    {
        var suggestion = await _suggestionRepository.GetByIdAsync(request.SuggestionId);

        if (suggestion == null || suggestion.IsApproved != null)
        {
            return false;
        }

        suggestion.IsApproved = true;
        suggestion.ModeratorDescription = request.Description;
        suggestion.UpdatedAt = DateTime.UtcNow;
        
        await _suggestionRepository.UpdateAsync(suggestion);

        return true;
    }
}
