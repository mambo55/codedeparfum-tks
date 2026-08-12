using CodeDeParfum.Domain.Entities;

namespace CodeDeParfum.Domain.Interfaces;

public interface IPerfumeSuggestionRepository : IRepository<PerfumeSuggestion>
{
    Task<List<PerfumeSuggestion>> GetPendingSuggestionsAsync(CancellationToken cancellationToken = default);
    Task<List<PerfumeSuggestion>> GetApprovedSuggestionsAsync(CancellationToken cancellationToken = default);
}
