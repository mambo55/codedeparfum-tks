namespace CodeDeParfum.Application.Interfaces;

public interface IAuthService
{

    Task<bool> RegisterUserAsync(string email, string password, string displayName);


    Task<string> LoginUserAsync(string email, string password);

    Task BanUserAsync(Guid userId, DateTime? expirationDate);

    Task<string> GetUserNameAsync(Guid userId);

    Task<bool> IsUserAdminAsync(Guid userId);

    Task<bool> IsUserStaffAsync(Guid userId);
}