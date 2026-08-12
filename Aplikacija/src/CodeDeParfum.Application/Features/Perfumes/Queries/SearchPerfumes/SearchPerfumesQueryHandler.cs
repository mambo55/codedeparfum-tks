using AutoMapper;
using CodeDeParfum.Application.DTOs;
using CodeDeParfum.Domain.Interfaces;
using MediatR;

namespace CodeDeParfum.Application.Features.Perfumes.Queries.SearchPerfumes;

public class SearchPerfumesQueryHandler : IRequestHandler<SearchPerfumesQuery, IReadOnlyList<PerfumeDto>>
{
    private readonly IPerfumeRepository _perfumeRepository;
    private readonly IMapper _mapper;

    public SearchPerfumesQueryHandler(IPerfumeRepository perfumeRepository, IMapper mapper)
    {
        _perfumeRepository = perfumeRepository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<PerfumeDto>> Handle(SearchPerfumesQuery request, CancellationToken cancellationToken)
    {

        var perfumes = await _perfumeRepository.SearchAsync(
            request.SearchTerm,
            request.BrandName,
            request.NoteName,
            request.Year,
            request.SortByRatingDesc,
            request.PageNumber,
            request.PageSize);

        return _mapper.Map<IReadOnlyList<PerfumeDto>>(perfumes);
    }
}