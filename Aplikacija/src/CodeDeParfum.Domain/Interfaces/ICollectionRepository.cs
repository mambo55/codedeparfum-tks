using CodeDeParfum.Domain.Entities;

namespace CodeDeParfum.Domain.Interfaces;

public interface ICollectionRepository : IRepository<Collection>
{
    Task<Collection?> GetUserCollectionItemAsync(Guid userId, Guid perfumeId);
    Task<IReadOnlyList<Collection>> GetUserCollectionAsync(Guid userId);
}
