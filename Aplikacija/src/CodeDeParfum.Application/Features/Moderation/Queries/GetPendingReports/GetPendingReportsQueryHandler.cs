using AutoMapper;
using CodeDeParfum.Application.DTOs;
using CodeDeParfum.Domain.Interfaces;
using MediatR;

namespace CodeDeParfum.Application.Features.Moderation.Queries.GetPendingReports;

public class GetPendingReportsQueryHandler : IRequestHandler<GetPendingReportsQuery, List<ReportDto>>
{
    private readonly IReviewReportRepository _reportRepository;
    private readonly IMapper _mapper;

    public GetPendingReportsQueryHandler(IReviewReportRepository reportRepository, IMapper mapper)
    {
        _reportRepository = reportRepository;
        _mapper = mapper;
    }

    public async Task<List<ReportDto>> Handle(GetPendingReportsQuery request, CancellationToken cancellationToken)
    {
        var reportsDb = await _reportRepository.GetUnresolvedReportsWithReviewsAsync(cancellationToken);
        
        return _mapper.Map<List<ReportDto>>(reportsDb);
    }
}
