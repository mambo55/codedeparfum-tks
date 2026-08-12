using MediatR;

namespace CodeDeParfum.Application.Features.Moderation.Commands.ReportReview;

public class ReportReviewCommand : IRequest<Guid>
{
    public Guid ReviewId { get; set; }
    public Guid ReporterId { get; set; }
    public string Reason { get; set; } = string.Empty;
}
