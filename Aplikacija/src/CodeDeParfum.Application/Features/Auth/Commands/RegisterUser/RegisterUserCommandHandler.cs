using MediatR;
using CodeDeParfum.Application.Interfaces;

namespace CodeDeParfum.Application.Features.Auth.Commands.RegisterUser;

public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, bool>
{
    private readonly IAuthService _authService;

    public RegisterUserCommandHandler(IAuthService authService)
    {
        _authService = authService;
    }

    public async Task<bool> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var result = await _authService.RegisterUserAsync(
            request.Email, 
            request.Password, 
            request.DisplayName);

        return result;
    }
}