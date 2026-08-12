using AutoMapper;
using CodeDeParfum.Application.DTOs;
using CodeDeParfum.Domain.Interfaces;
using MediatR;

namespace CodeDeParfum.Application.Features.Perfumes.Queries.GetPerfumeById;

public class GetPerfumeByIdQueryHandler : IRequestHandler<GetPerfumeByIdQuery, PerfumeDto?>
{
    private readonly IPerfumeRepository _perfumeRepository;
    private readonly IMapper _mapper;

    public GetPerfumeByIdQueryHandler(IPerfumeRepository perfumeRepository, IMapper mapper)
    {
        _perfumeRepository = perfumeRepository;
        _mapper = mapper;
    }

    public async Task<PerfumeDto?> Handle(GetPerfumeByIdQuery request, CancellationToken cancellationToken)
    {

        var perfume = await _perfumeRepository.GetPerfumeWithDetailsAsync(request.Id);

        if (perfume == null)
        {
            return null;
        }

        return _mapper.Map<PerfumeDto>(perfume);
    }
}