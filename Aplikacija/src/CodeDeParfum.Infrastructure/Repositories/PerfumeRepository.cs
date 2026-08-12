using CodeDeParfum.Domain.Entities;
using CodeDeParfum.Domain.Interfaces;
using CodeDeParfum.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CodeDeParfum.Infrastructure.Repositories;


public class PerfumeRepository : Repository<Perfume>, IPerfumeRepository
{
    public PerfumeRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }

    public override async Task<IReadOnlyList<Perfume>> GetAllAsync()
    {
        return await _dbContext.Perfumes
            .Include(p => p.Brand)
            .Include(p => p.PerfumeNotes)
                .ThenInclude(pn => pn.Note)
            .ToListAsync();
    }

    public async Task<Perfume?> GetPerfumeWithDetailsAsync(Guid id)
    {
        return await _dbContext.Perfumes
            .Include(p => p.Brand)
            .Include(p => p.PerfumeNotes)
                .ThenInclude(pn => pn.Note)
            .Include(p => p.Reviews)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IReadOnlyList<Perfume>> GetPerfumesByBrandAsync(Guid brandId)
    {
        return await _dbContext.Perfumes
            .Where(p => p.BrandId == brandId)
            .Include(p => p.Brand)
            .ToListAsync();
    }
    public async Task<IReadOnlyList<Perfume>> SearchAsync(string? searchTerm, string? brandName, string? noteName, int? year, bool sortByRatingDesc, int pageNumber, int pageSize)
    {

        var query = _dbContext.Perfumes
            .Include(p => p.Brand)
            .Include(p => p.PerfumeNotes)
                .ThenInclude(pn => pn.Note)
            .Include(p => p.Reviews)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var searchLower = searchTerm.ToLower();
            query = query.Where(p => p.Name.ToLower().StartsWith(searchLower));
        }

        if (!string.IsNullOrWhiteSpace(brandName))
        {
            var brandLower = brandName.ToLower();
            query = query.Where(p => p.Brand.Name.ToLower().StartsWith(brandLower));
        }

        if (!string.IsNullOrWhiteSpace(noteName))
        {
            var noteLower = noteName.ToLower();
            query = query.Where(p => p.PerfumeNotes.Any(pn => pn.Note.Name.ToLower().Contains(noteLower)));
        }

        if (year.HasValue)
        {
            query = query.Where(p => p.Year == year.Value);
        }

        if (sortByRatingDesc)
        {
            query = query.OrderByDescending(p => p.Reviews.Any() ? p.Reviews.Average(r => r.Rating) : 0.0);
        }
        else
        {
            query = query.OrderBy(p => p.Name);
        }

        return await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }
}