using CodeDeParfum.Domain.Entities;
using CodeDeParfum.Domain.Interfaces;
using CodeDeParfum.Infrastructure.Persistence;

namespace CodeDeParfum.Infrastructure.Repositories;

public class ReviewRepository : Repository<Review>, IReviewRepository
{
    public ReviewRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }
}
