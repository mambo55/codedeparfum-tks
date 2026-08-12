using MediatR;

namespace CodeDeParfum.Application.Features.Auth.Commands.RegisterUser;


public class RegisterUserCommand : IRequest<bool>
{
    public string Email { get; set; } = string.Empty;
    
    public string Password { get; set; } = string.Empty;
    
    public string DisplayName { get; set; } = string.Empty;
}