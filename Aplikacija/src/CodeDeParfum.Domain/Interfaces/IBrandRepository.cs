using CodeDeParfum.Domain.Entities;

namespace CodeDeParfum.Domain.Interfaces;

public interface IBrandRepository : IRepository<Brand>
{
    Task<Brand?> GetBrandByNameAsync(string name, CancellationToken cancellationToken = default);
}
