using AutoMapper;
using CodeDeParfum.Application.DTOs;
using CodeDeParfum.Domain.Entities;
using CodeDeParfum.Domain.Interfaces;
using MediatR;

namespace CodeDeParfum.Application.Features.Common.Queries;

public class GetAllNotesQuery : IRequest<IReadOnlyList<NoteDto>> { }

public class GetAllNotesQueryHandler : IRequestHandler<GetAllNotesQuery, IReadOnlyList<NoteDto>>
{
    private readonly IRepository<Note> _noteRepository;
    private readonly IMapper _mapper;

    public GetAllNotesQueryHandler(IRepository<Note> noteRepo, IMapper mapper)
    {
        _noteRepository = noteRepo;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<NoteDto>> Handle(GetAllNotesQuery request, CancellationToken cancellationToken)
    {
        var notes = await _noteRepository.GetAllAsync();
        return _mapper.Map<IReadOnlyList<NoteDto>>(notes);
    }
}