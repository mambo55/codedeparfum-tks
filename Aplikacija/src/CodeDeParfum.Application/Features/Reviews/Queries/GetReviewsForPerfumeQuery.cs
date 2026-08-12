using CodeDeParfum.Application.DTOs;
using MediatR;

namespace CodeDeParfum.Application.Features.Reviews.Queries;


public class GetReviewsForPerfumeQuery : IRequest<List<ReviewDto>>
{
    public Guid PerfumeId { get; set; }

    public GetReviewsForPerfumeQuery(Guid perfumeId)
    {
        PerfumeId = perfumeId;
    }
}