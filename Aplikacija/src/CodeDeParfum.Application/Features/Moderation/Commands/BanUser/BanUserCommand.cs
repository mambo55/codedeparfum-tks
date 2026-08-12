using MediatR;

namespace CodeDeParfum.Application.Features.Moderation.Commands.BanUser;

public class BanUserCommand : IRequest<bool>
{
    public Guid BanRequestId { get; set; }
    public string Duration { get; set; } = string.Empty;
}
