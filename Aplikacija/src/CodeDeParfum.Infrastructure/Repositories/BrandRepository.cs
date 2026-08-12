using CodeDeParfum.Domain.Entities;
using CodeDeParfum.Domain.Interfaces;
using CodeDeParfum.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CodeDeParfum.Infrastructure.Repositories;

public class BrandRepository : Repository<Brand>, IBrandRepository
{
    public BrandRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<Brand?> GetBrandByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Brands
            .FirstOrDefaultAsync(b => b.Name.ToLower() == name.ToLower(), cancellationToken);
    }
}
