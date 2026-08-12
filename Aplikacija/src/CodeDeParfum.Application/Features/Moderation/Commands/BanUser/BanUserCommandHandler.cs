using CodeDeParfum.Application.Interfaces;
using CodeDeParfum.Domain.Interfaces;
using MediatR;

namespace CodeDeParfum.Application.Features.Moderation.Commands.BanUser;

public class BanUserCommandHandler : IRequestHandler<BanUserCommand, bool>
{
    private readonly IBanRequestRepository _banRequestRepository;
    private readonly IAuthService _authService;

    public BanUserCommandHandler(IBanRequestRepository banRequestRepository, IAuthService authService)
    {
        _banRequestRepository = banRequestRepository;
        _authService = authService;
    }

    public async Task<bool> Handle(BanUserCommand request, CancellationToken cancellationToken)
    {
        var banRequest = await _banRequestRepository.GetByIdAsync(request.BanRequestId);

        if (banRequest == null || banRequest.IsResolved) return false;

        if (request.Duration != "Reject")
        {
            DateTime? expiration = request.Duration switch
            {
                "1Day" => DateTime.UtcNow.AddDays(1),
                "1Week" => DateTime.UtcNow.AddDays(7),
                "1Month" => DateTime.UtcNow.AddMonths(1),
                "Permanent" => DateTime.MaxValue,
                _ => DateTime.MaxValue
            };
            
            await _authService.BanUserAsync(banRequest.UserId, expiration);
        }

        banRequest.IsResolved = true;
        await _banRequestRepository.UpdateAsync(banRequest);

        return true;
    }
}
