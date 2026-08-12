using CodeDeParfum.Domain.Entities;
using CodeDeParfum.Domain.Interfaces;
using MediatR;

namespace CodeDeParfum.Application.Features.Suggestions.Commands.CreatePerfumeFromSuggestion;

public class CreatePerfumeFromSuggestionCommandHandler : IRequestHandler<CreatePerfumeFromSuggestionCommand, bool>
{
    private readonly IPerfumeSuggestionRepository _suggestionRepository;
    private readonly IPerfumeRepository _perfumeRepository;

    public CreatePerfumeFromSuggestionCommandHandler(
        IPerfumeSuggestionRepository suggestionRepository,
        IPerfumeRepository perfumeRepository)
    {
        _suggestionRepository = suggestionRepository;
        _perfumeRepository = perfumeRepository;
    }

    public async Task<bool> Handle(CreatePerfumeFromSuggestionCommand request, CancellationToken cancellationToken)
    {
        var suggestion = await _suggestionRepository.GetByIdAsync(request.SuggestionId);

        if (suggestion == null || suggestion.IsApproved != true || suggestion.IsProcessed)
        {
            return false;
        }

        var newPerfume = new Perfume
        {
            Id = Guid.NewGuid(),
            Name = suggestion.PerfumeName,
            BrandId = request.BrandId,
            Year = suggestion.Year,
            Description = suggestion.ModeratorDescription,
            ImageUrl = !string.IsNullOrWhiteSpace(request.ImageUrl) ? request.ImageUrl : suggestion.ImageUrl,
            CreatedAt = DateTime.UtcNow
        };

        foreach (var noteId in request.TopNoteIds)
        {
            newPerfume.PerfumeNotes.Add(new PerfumeNote { NoteId = noteId, Category = CodeDeParfum.Domain.Enums.NoteCategory.Top });
        }
        foreach (var noteId in request.MiddleNoteIds)
        {
            newPerfume.PerfumeNotes.Add(new PerfumeNote { NoteId = noteId, Category = CodeDeParfum.Domain.Enums.NoteCategory.Middle });
        }
        foreach (var noteId in request.BaseNoteIds)
        {
            newPerfume.PerfumeNotes.Add(new PerfumeNote { NoteId = noteId, Category = CodeDeParfum.Domain.Enums.NoteCategory.Base });
        }

        await _perfumeRepository.AddAsync(newPerfume);

        suggestion.IsProcessed = true;
        suggestion.UpdatedAt = DateTime.UtcNow;
        await _suggestionRepository.UpdateAsync(suggestion);

        return true;
    }
}
