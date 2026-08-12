using CodeDeParfum.Domain.Entities;
using CodeDeParfum.Domain.Interfaces;
using CodeDeParfum.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CodeDeParfum.Infrastructure.Repositories;

public class BanRequestRepository : Repository<BanRequest>, IBanRequestRepository
{
    public BanRequestRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<List<BanRequest>> GetUnresolvedBanRequestsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.BanRequests
            .Where(b => !b.IsResolved)
            .OrderBy(b => b.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}
