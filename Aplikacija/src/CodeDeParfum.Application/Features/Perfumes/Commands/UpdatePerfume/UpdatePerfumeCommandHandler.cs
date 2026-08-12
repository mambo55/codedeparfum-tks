using CodeDeParfum.Domain.Interfaces;
using MediatR;

namespace CodeDeParfum.Application.Features.Perfumes.Commands.UpdatePerfume;

public class UpdatePerfumeCommandHandler : IRequestHandler<UpdatePerfumeCommand, bool>
{
    private readonly IPerfumeRepository _perfumeRepository;

    public UpdatePerfumeCommandHandler(IPerfumeRepository perfumeRepository)
    {
        _perfumeRepository = perfumeRepository;
    }

    public async Task<bool> Handle(UpdatePerfumeCommand request, CancellationToken cancellationToken)
    {

        var perfume = await _perfumeRepository.GetPerfumeWithDetailsAsync(request.Id);

        if (perfume == null)
        {
            return false;
        }

        perfume.Name = request.Name;
        perfume.Year = request.Year;
        perfume.Description = request.Description;
        perfume.ImageUrl = request.ImageUrl;
        perfume.BrandId = request.BrandId;

        perfume.PerfumeNotes.Clear();
        foreach (var noteId in request.TopNoteIds)
        {
            perfume.PerfumeNotes.Add(new CodeDeParfum.Domain.Entities.PerfumeNote { NoteId = noteId, Category = CodeDeParfum.Domain.Enums.NoteCategory.Top });
        }
        foreach (var noteId in request.MiddleNoteIds)
        {
            perfume.PerfumeNotes.Add(new CodeDeParfum.Domain.Entities.PerfumeNote { NoteId = noteId, Category = CodeDeParfum.Domain.Enums.NoteCategory.Middle });
        }
        foreach (var noteId in request.BaseNoteIds)
        {
            perfume.PerfumeNotes.Add(new CodeDeParfum.Domain.Entities.PerfumeNote { NoteId = noteId, Category = CodeDeParfum.Domain.Enums.NoteCategory.Base });
        }

        perfume.UpdatedAt = DateTime.UtcNow;

        await _perfumeRepository.UpdateAsync(perfume);

        return true;
    }
}