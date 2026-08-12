using CodeDeParfum.Application.DTOs;
using CodeDeParfum.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CodeDeParfum.Application.Features.Reviews.Queries;

public class GetReviewsForPerfumeQueryHandler : IRequestHandler<GetReviewsForPerfumeQuery, List<ReviewDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IAuthService _authService;

    public GetReviewsForPerfumeQueryHandler(IApplicationDbContext context, IAuthService authService)
    {
        _context = context;
        _authService = authService;
    }

    public async Task<List<ReviewDto>> Handle(GetReviewsForPerfumeQuery request, CancellationToken cancellationToken)
    {
        var reviews = await _context.Reviews
            .Where(r => r.PerfumeId == request.PerfumeId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);

        var result = new List<ReviewDto>();

        foreach (var review in reviews)
        {
            var userName = await _authService.GetUserNameAsync(review.UserId);
            var isStaff = await _authService.IsUserStaffAsync(review.UserId);
            result.Add(new ReviewDto
            {
                Id = review.Id,
                UserId = review.UserId,
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt,
                UserName = userName,
                IsStaff = isStaff
            });
        }

        return result;
    }
}