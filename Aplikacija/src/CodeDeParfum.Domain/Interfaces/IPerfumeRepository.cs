using CodeDeParfum.Domain.Entities;

namespace CodeDeParfum.Domain.Interfaces;


public interface IPerfumeRepository : IRepository<Perfume>
{

    Task<Perfume?> GetPerfumeWithDetailsAsync(Guid id);
    
    Task<IReadOnlyList<Perfume>> GetPerfumesByBrandAsync(Guid brandId);

    Task<IReadOnlyList<Perfume>> SearchAsync(string? searchTerm, string? brandName, string? noteName, int? year, bool sortByRatingDesc, int pageNumber, int pageSize);
}