using CodeDeParfum.Domain.Entities;

namespace CodeDeParfum.Domain.Interfaces;

public interface IBanRequestRepository : IRepository<BanRequest>
{
    Task<List<BanRequest>> GetUnresolvedBanRequestsAsync(CancellationToken cancellationToken = default);
}
