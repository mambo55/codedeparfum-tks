using AutoMapper;
using CodeDeParfum.Application.DTOs;
using CodeDeParfum.Application.Interfaces;
using CodeDeParfum.Domain.Interfaces;
using MediatR;

namespace CodeDeParfum.Application.Features.Moderation.Queries.GetBanRequests;

public class GetBanRequestsQueryHandler : IRequestHandler<GetBanRequestsQuery, List<BanRequestDto>>
{
    private readonly IBanRequestRepository _banRequestRepository;
    private readonly IMapper _mapper;
    private readonly IAuthService _authService;

    public GetBanRequestsQueryHandler(IBanRequestRepository banRequestRepository, IMapper mapper, IAuthService authService)
    {
        _banRequestRepository = banRequestRepository;
        _mapper = mapper;
        _authService = authService;
    }

    public async Task<List<BanRequestDto>> Handle(GetBanRequestsQuery request, CancellationToken cancellationToken)
    {
        var banRequestsDb = await _banRequestRepository.GetUnresolvedBanRequestsAsync(cancellationToken);
        
        var dtos = _mapper.Map<List<BanRequestDto>>(banRequestsDb);

        foreach (var dto in dtos)
        {
            dto.UserEmail = await _authService.GetUserNameAsync(dto.UserId);
            dto.ModeratorEmail = await _authService.GetUserNameAsync(dto.ModeratorId);
        }

        return dtos;
    }
}
