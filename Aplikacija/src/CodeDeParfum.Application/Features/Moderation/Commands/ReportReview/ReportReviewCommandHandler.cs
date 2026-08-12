using CodeDeParfum.Application.Interfaces;
using CodeDeParfum.Domain.Entities;
using CodeDeParfum.Domain.Interfaces;
using MediatR;

namespace CodeDeParfum.Application.Features.Moderation.Commands.ReportReview;

public class ReportReviewCommandHandler : IRequestHandler<ReportReviewCommand, Guid>
{
    private readonly IReviewReportRepository _reportRepository;
    private readonly IReviewRepository _reviewRepository;

    public ReportReviewCommandHandler(IReviewReportRepository reportRepository, IReviewRepository reviewRepository)
    {
        _reportRepository = reportRepository;
        _reviewRepository = reviewRepository;
    }

    public async Task<Guid> Handle(ReportReviewCommand request, CancellationToken cancellationToken)
    {
        var review = await _reviewRepository.GetByIdAsync(request.ReviewId);
        if (review == null) throw new Exception("Recenzija nije pronađena.");

        var report = new ReviewReport
        {
            Id = Guid.NewGuid(),
            ReviewId = request.ReviewId,
            ReporterId = request.ReporterId,
            Reason = request.Reason,
            IsResolved = false,
            CreatedAt = DateTime.UtcNow
        };

        await _reportRepository.AddAsync(report);

        return report.Id;
    }
}
