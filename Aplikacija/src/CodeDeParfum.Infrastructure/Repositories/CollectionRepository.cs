using CodeDeParfum.Domain.Entities;
using CodeDeParfum.Domain.Interfaces;
using CodeDeParfum.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CodeDeParfum.Infrastructure.Repositories;

public class CollectionRepository : Repository<Collection>, ICollectionRepository
{
    public CollectionRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<Collection?> GetUserCollectionItemAsync(Guid userId, Guid perfumeId)
    {
        return await _dbContext.Collections
            .FirstOrDefaultAsync(c => c.PerfumeId == perfumeId && c.UserId == userId);
    }

    public async Task<IReadOnlyList<Collection>> GetUserCollectionAsync(Guid userId)
    {
        return await _dbContext.Collections
            .Include(c => c.Perfume)
                .ThenInclude(p => p.Brand)
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
    }
}
