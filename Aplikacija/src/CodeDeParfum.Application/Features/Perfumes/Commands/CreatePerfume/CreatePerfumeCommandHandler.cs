using CodeDeParfum.Domain.Entities;
using CodeDeParfum.Domain.Interfaces;
using MediatR;

namespace CodeDeParfum.Application.Features.Perfumes.Commands.CreatePerfume;

public class CreatePerfumeCommandHandler : IRequestHandler<CreatePerfumeCommand, Guid>
{
    private readonly IPerfumeRepository _perfumeRepository;

    public CreatePerfumeCommandHandler(IPerfumeRepository perfumeRepository)
    {
        _perfumeRepository = perfumeRepository;
    }

    public async Task<Guid> Handle(CreatePerfumeCommand request, CancellationToken cancellationToken)
    {

        var perfume = new Perfume
        {
            Name = request.Name,
            Year = request.Year,
            Description = request.Description,
            ImageUrl = request.ImageUrl,
            BrandId = request.BrandId
        };

        foreach (var noteId in request.TopNoteIds)
        {
            perfume.PerfumeNotes.Add(new PerfumeNote { NoteId = noteId, Category = CodeDeParfum.Domain.Enums.NoteCategory.Top });
        }
        foreach (var noteId in request.MiddleNoteIds)
        {
            perfume.PerfumeNotes.Add(new PerfumeNote { NoteId = noteId, Category = CodeDeParfum.Domain.Enums.NoteCategory.Middle });
        }
        foreach (var noteId in request.BaseNoteIds)
        {
            perfume.PerfumeNotes.Add(new PerfumeNote { NoteId = noteId, Category = CodeDeParfum.Domain.Enums.NoteCategory.Base });
        }

        var createdPerfume = await _perfumeRepository.AddAsync(perfume);

        return createdPerfume.Id;
    }
}