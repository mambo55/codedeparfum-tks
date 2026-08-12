using CodeDeParfum.Application.Interfaces;
using CodeDeParfum.Domain.Entities;
using CodeDeParfum.Domain.Interfaces;
using MediatR;

namespace CodeDeParfum.Application.Features.Suggestions.Commands.CreateSuggestion;

public class CreateSuggestionCommandHandler : IRequestHandler<CreateSuggestionCommand, Guid>
{
    private readonly IPerfumeSuggestionRepository _suggestionRepository;

    public CreateSuggestionCommandHandler(IPerfumeSuggestionRepository suggestionRepository)
    {
        _suggestionRepository = suggestionRepository;
    }

    public async Task<Guid> Handle(CreateSuggestionCommand request, CancellationToken cancellationToken)
    {
        var suggestion = new PerfumeSuggestion
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            PerfumeName = request.PerfumeName,
            BrandName = request.BrandName,
            Description = request.Description,
            Year = request.Year,
            Notes = request.Notes,
            ImageUrl = request.ImageUrl,
            IsApproved = null,
            CreatedAt = DateTime.UtcNow,
            SubmittedAt = DateTime.UtcNow
        };

        await _suggestionRepository.AddAsync(suggestion);

        return suggestion.Id;
    }
}
