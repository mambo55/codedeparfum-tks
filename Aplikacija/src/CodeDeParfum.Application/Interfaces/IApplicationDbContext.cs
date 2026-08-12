using CodeDeParfum.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace CodeDeParfum.Application.Interfaces;


public interface IApplicationDbContext
{
    DbSet<Perfume> Perfumes { get; }
    DbSet<Review> Reviews { get; }
    DbSet<Brand> Brands { get; }
    DbSet<Collection> Collections { get; }
    DbSet<PerfumeSuggestion> PerfumeSuggestions { get; }
    DbSet<ReviewReport> ReviewReports { get; }
    DbSet<BanRequest> BanRequests { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}