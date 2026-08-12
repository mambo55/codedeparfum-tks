using CodeDeParfum.Application.Interfaces;
using CodeDeParfum.Domain.Interfaces;
using CodeDeParfum.Infrastructure.Authentication;
using CodeDeParfum.Infrastructure.Identity;
using CodeDeParfum.Infrastructure.Persistence;
using CodeDeParfum.Infrastructure.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CodeDeParfum.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

        services.AddScoped<IApplicationDbContext, ApplicationDbContext>();

        services.AddIdentityCore<ApplicationUser>()
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>();

        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();


        services.AddScoped<IAuthService, AuthService>();


        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IPerfumeRepository, PerfumeRepository>();
        services.AddScoped<ICollectionRepository, CollectionRepository>();
        services.AddScoped<IPerfumeSuggestionRepository, PerfumeSuggestionRepository>();
        services.AddScoped<IReviewReportRepository, ReviewReportRepository>();
        services.AddScoped<IBanRequestRepository, BanRequestRepository>();
        services.AddScoped<IBrandRepository, BrandRepository>();
        services.AddScoped<IReviewRepository, ReviewRepository>();

        services.AddScoped<IEmailService, CodeDeParfum.Infrastructure.Services.EmailService>();

        return services;
    }
}