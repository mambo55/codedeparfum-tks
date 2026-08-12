using CodeDeParfum.Domain.Entities;
using CodeDeParfum.Domain.Interfaces;
using CodeDeParfum.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CodeDeParfum.Infrastructure.Repositories;

public class PerfumeSuggestionRepository : Repository<PerfumeSuggestion>, IPerfumeSuggestionRepository
{
    public PerfumeSuggestionRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<List<PerfumeSuggestion>> GetPendingSuggestionsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.PerfumeSuggestions
            .Where(s => s.IsApproved == null)
            .OrderBy(s => s.SubmittedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<PerfumeSuggestion>> GetApprovedSuggestionsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.PerfumeSuggestions
            .Where(s => s.IsApproved == true && !s.IsProcessed)
            .OrderBy(s => s.SubmittedAt)
            .ToListAsync(cancellationToken);
    }
}
