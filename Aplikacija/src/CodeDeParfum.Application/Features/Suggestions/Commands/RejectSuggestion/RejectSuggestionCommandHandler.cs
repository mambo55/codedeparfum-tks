using CodeDeParfum.Application.Interfaces;
using CodeDeParfum.Domain.Interfaces;
using MediatR;

namespace CodeDeParfum.Application.Features.Suggestions.Commands.RejectSuggestion;

public class RejectSuggestionCommandHandler : IRequestHandler<RejectSuggestionCommand, bool>
{
    private readonly IPerfumeSuggestionRepository _suggestionRepository;

    public RejectSuggestionCommandHandler(IPerfumeSuggestionRepository suggestionRepository)
    {
        _suggestionRepository = suggestionRepository;
    }

    public async Task<bool> Handle(RejectSuggestionCommand request, CancellationToken cancellationToken)
    {
        var suggestion = await _suggestionRepository.GetByIdAsync(request.SuggestionId);

        if (suggestion == null || suggestion.IsApproved != null)
        {
            return false;
        }

        suggestion.IsApproved = false;
        suggestion.UpdatedAt = DateTime.UtcNow;

        await _suggestionRepository.UpdateAsync(suggestion);

        return true;
    }
}
