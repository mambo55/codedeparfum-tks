using CodeDeParfum.Application.Interfaces;
using MediatR;

namespace CodeDeParfum.Application.Features.Auth.Queries.LoginUser;

public class LoginUserQueryHandler : IRequestHandler<LoginUserQuery, string>
{
    private readonly IAuthService _authService;

    public LoginUserQueryHandler(IAuthService authService)
    {
        _authService = authService;
    }

    public async Task<string> Handle(LoginUserQuery request, CancellationToken cancellationToken)
    {



        var token = await _authService.LoginUserAsync(request.Email, request.Password);

        return token;
    }
}