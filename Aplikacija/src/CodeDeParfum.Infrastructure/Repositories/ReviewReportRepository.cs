using CodeDeParfum.Domain.Entities;
using CodeDeParfum.Domain.Interfaces;
using CodeDeParfum.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CodeDeParfum.Infrastructure.Repositories;

public class ReviewReportRepository : Repository<ReviewReport>, IReviewReportRepository
{
    public ReviewReportRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<List<ReviewReport>> GetUnresolvedReportsWithReviewsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.ReviewReports
            .Include(r => r.Review)
            .Where(r => !r.IsResolved)
            .OrderBy(r => r.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<ReviewReport?> GetReportWithReviewByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ReviewReports
            .Include(r => r.Review)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }
}
