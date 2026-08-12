using CodeDeParfum.Application.DTOs;
using MediatR;

namespace CodeDeParfum.Application.Features.Moderation.Queries.GetPendingReports;

public class GetPendingReportsQuery : IRequest<List<ReportDto>>
{
}
