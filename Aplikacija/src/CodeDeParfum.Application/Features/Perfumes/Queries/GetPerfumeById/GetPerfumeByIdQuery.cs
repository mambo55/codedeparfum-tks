using CodeDeParfum.Application.DTOs;
using MediatR;

namespace CodeDeParfum.Application.Features.Perfumes.Queries.GetPerfumeById;

public class GetPerfumeByIdQuery : IRequest<PerfumeDto?>
{
    public Guid Id { get; set; }

    public GetPerfumeByIdQuery(Guid id)
    {
        Id = id;
    }
}