using CodeDeParfum.Application.DTOs;
using MediatR;

namespace CodeDeParfum.Application.Features.Moderation.Queries.GetBanRequests;

public class GetBanRequestsQuery : IRequest<List<BanRequestDto>>
{
}
