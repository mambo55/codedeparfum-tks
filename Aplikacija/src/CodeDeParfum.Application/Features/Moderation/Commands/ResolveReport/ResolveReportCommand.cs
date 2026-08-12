using MediatR;

namespace CodeDeParfum.Application.Features.Moderation.Commands.ResolveReport;

public class ResolveReportCommand : IRequest<bool>
{
    public Guid ReportId { get; set; }
    public Guid ModeratorId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? CustomReason { get; set; }
}
