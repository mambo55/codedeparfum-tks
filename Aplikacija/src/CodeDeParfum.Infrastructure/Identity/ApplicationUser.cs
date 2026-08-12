using Microsoft.AspNetCore.Identity;

namespace CodeDeParfum.Infrastructure.Identity;


public class ApplicationUser : IdentityUser
{

    public string DisplayName { get; set; } = string.Empty;

    public string? AvatarUrl { get; set; } 

    public DateTime? BanExpirationDate { get; set; }
}