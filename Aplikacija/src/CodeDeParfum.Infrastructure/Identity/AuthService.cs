using CodeDeParfum.Application.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace CodeDeParfum.Infrastructure.Identity;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;

    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IEmailService _emailService;

    public AuthService(UserManager<ApplicationUser> userManager, IJwtTokenGenerator jwtTokenGenerator, IEmailService emailService)
    {
        _userManager = userManager;
        _jwtTokenGenerator = jwtTokenGenerator;
        _emailService = emailService;
    }

    public async Task<bool> RegisterUserAsync(string email, string password, string displayName)
    {
        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            DisplayName = displayName
        };

        var identityResult = await _userManager.CreateAsync(user, password);
        
        if (identityResult.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, "User");

            var subject = "Dobrodošli u Code de Parfum!";
            var body = $"Poštovani {displayName},\n\nUspešno ste kreirali nalog na Code de Parfum portalu.\nUživajte u pretraživanju parfema i ostavljanju recenzija!\n\nVaš Code de Parfum tim.";
            await _emailService.SendEmailAsync(email, subject, body);
        }

        return identityResult.Succeeded;
    }

    public async Task<string> LoginUserAsync(string email, string password)
    {

        var user = await _userManager.FindByEmailAsync(email);
        
        if (user == null)
        {

            throw new UnauthorizedAccessException("Pogrešan email ili lozinka.");
        }

        var isPasswordValid = await _userManager.CheckPasswordAsync(user, password);
        
        if (!isPasswordValid)
        {
            throw new UnauthorizedAccessException("Pogrešan email ili lozinka.");
        }

        if (user.BanExpirationDate.HasValue && user.BanExpirationDate.Value > DateTime.UtcNow)
        {
            throw new UnauthorizedAccessException($"Vaš nalog je suspendovan do: {user.BanExpirationDate.Value.ToLocalTime():dd.MM.yyyy HH:mm}");
        }
        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? "User";

        var token = _jwtTokenGenerator.GenerateToken(Guid.Parse(user.Id), user.Email!, role, user.DisplayName);

        return token;
    }

    public async Task BanUserAsync(Guid userId, DateTime? expirationDate)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user != null)
        {
            user.BanExpirationDate = expirationDate;
            await _userManager.UpdateAsync(user);
        }
    }

    public async Task<string> GetUserNameAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        return user?.DisplayName ?? user?.Email ?? "Korisnik";
    }

    public async Task<bool> IsUserAdminAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null) return false;
        
        return await _userManager.IsInRoleAsync(user, "Admin");
    }

    public async Task<bool> IsUserStaffAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null) return false;
        
        return await _userManager.IsInRoleAsync(user, "Admin") || await _userManager.IsInRoleAsync(user, "Moderator");
    }
}