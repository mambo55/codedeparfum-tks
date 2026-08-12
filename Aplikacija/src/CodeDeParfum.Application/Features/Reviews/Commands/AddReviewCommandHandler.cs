using CodeDeParfum.Domain.Entities;
using CodeDeParfum.Application.Interfaces;
using MediatR;

namespace CodeDeParfum.Application.Features.Reviews.Commands;

public class AddReviewCommandHandler : IRequestHandler<AddReviewCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public AddReviewCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(AddReviewCommand request, CancellationToken cancellationToken)
    {

        var review = new Review
        {
            PerfumeId = request.PerfumeId,
            UserId = request.UserId,
            Rating = request.Rating,
            Comment = request.Comment,
            CreatedAt = DateTime.UtcNow
        };

        _context.Reviews.Add(review);

        await _context.SaveChangesAsync(cancellationToken);

        return review.Id;
    }
}