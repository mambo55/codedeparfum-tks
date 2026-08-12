using CodeDeParfum.Application.Interfaces;
using CodeDeParfum.Domain.Entities;
using CodeDeParfum.Domain.Interfaces;
using MediatR;

namespace CodeDeParfum.Application.Features.Moderation.Commands.ResolveReport;

public class ResolveReportCommandHandler : IRequestHandler<ResolveReportCommand, bool>
{
    private readonly IReviewReportRepository _reportRepository;
    private readonly IReviewRepository _reviewRepository;
    private readonly IBanRequestRepository _banRequestRepository;

    public ResolveReportCommandHandler(IReviewReportRepository reportRepository, IReviewRepository reviewRepository, IBanRequestRepository banRequestRepository)
    {
        _reportRepository = reportRepository;
        _reviewRepository = reviewRepository;
        _banRequestRepository = banRequestRepository;
    }

    public async Task<bool> Handle(ResolveReportCommand request, CancellationToken cancellationToken)
    {
        var report = await _reportRepository.GetReportWithReviewByIdAsync(request.ReportId, cancellationToken);

        if (report == null || report.IsResolved) return false;

        if (request.Action == "RequestBan")
        {
            var banReq = new BanRequest
            {
                Id = Guid.NewGuid(),
                UserId = report.Review!.UserId,
                ModeratorId = request.ModeratorId,
                Reason = !string.IsNullOrWhiteSpace(request.CustomReason) 
                    ? request.CustomReason 
                    : "Zbog uvredljive recenzije: " + report.Review.Comment,
                IsResolved = false,
                CreatedAt = DateTime.UtcNow
            };
            await _banRequestRepository.AddAsync(banReq);
        }

        if (request.Action == "DeleteReview" || request.Action == "RequestBan")
        {
            if (report.Review != null)
            {
                await _reviewRepository.DeleteAsync(report.Review);
            }
            return true;
        }

        report.IsResolved = true;

        await _reportRepository.UpdateAsync(report);
        return true;
    }
}
