using CodeDeParfum.Application.Interfaces;
using MediatR;

namespace CodeDeParfum.Application.Features.Reviews.Commands;

public class DeleteReviewCommandHandler : IRequestHandler<DeleteReviewCommand, bool>
{
    private readonly IApplicationDbContext _context;
    private readonly IAuthService _authService;

    public DeleteReviewCommandHandler(IApplicationDbContext context, IAuthService authService)
    {
        _context = context;
        _authService = authService;
    }

    public async Task<bool> Handle(DeleteReviewCommand request, CancellationToken cancellationToken)
    {
        var review = await _context.Reviews.FindAsync(new object[] { request.ReviewId }, cancellationToken);

        if (review == null)
            return false;

        if (review.UserId != request.UserId && !request.IsAdminOrModerator)
            return false;

        if (!request.IsAdmin && request.IsAdminOrModerator && review.UserId != request.UserId)
        {
            var isTargetAdmin = await _authService.IsUserAdminAsync(review.UserId);
            if (isTargetAdmin)
            {
                return false;
            }
        }

        _context.Reviews.Remove(review);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
