using CodeDeParfum.Application.DTOs;
using MediatR;

namespace CodeDeParfum.Application.Features.Perfumes.Queries.SearchPerfumes;

public class SearchPerfumesQuery : IRequest<IReadOnlyList<PerfumeDto>>
{

    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 12;

    public string? SearchTerm { get; set; }
    public string? BrandName { get; set; }
    public string? NoteName { get; set; }
    public int? Year { get; set; }
    public bool SortByRatingDesc { get; set; } = false;
}