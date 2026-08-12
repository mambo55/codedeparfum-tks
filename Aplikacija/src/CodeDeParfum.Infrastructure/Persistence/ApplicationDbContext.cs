using CodeDeParfum.Application.Interfaces;
using CodeDeParfum.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using CodeDeParfum.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace CodeDeParfum.Infrastructure.Persistence;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>, IApplicationDbContext
{

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Perfume> Perfumes => Set<Perfume>();
    public DbSet<Note> Notes => Set<Note>();
    public DbSet<PerfumeNote> PerfumeNotes => Set<PerfumeNote>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Collection> Collections => Set<Collection>();
    public DbSet<PerfumeSuggestion> PerfumeSuggestions => Set<PerfumeSuggestion>();
    public DbSet<ReviewReport> ReviewReports => Set<ReviewReport>();
    public DbSet<BanRequest> BanRequests => Set<BanRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        base.OnModelCreating(modelBuilder);


        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

         modelBuilder.Seed(); 
    }
}