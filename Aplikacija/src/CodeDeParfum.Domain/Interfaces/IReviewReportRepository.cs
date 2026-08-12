using CodeDeParfum.Domain.Entities;

namespace CodeDeParfum.Domain.Interfaces;

public interface IReviewReportRepository : IRepository<ReviewReport>
{
    Task<List<ReviewReport>> GetUnresolvedReportsWithReviewsAsync(CancellationToken cancellationToken = default);
    Task<ReviewReport?> GetReportWithReviewByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
