using AutoMapper;
using CodeDeParfum.Application.DTOs;
using CodeDeParfum.Domain.Interfaces;
using MediatR;

namespace CodeDeParfum.Application.Features.Collections.Queries;

public class GetMyCollectionQuery : IRequest<IReadOnlyList<CollectionItemDto>>
{
    public Guid UserId { get; set; }

    public GetMyCollectionQuery(Guid userId)
    {
        UserId = userId;
    }
}

public class GetMyCollectionQueryHandler : IRequestHandler<GetMyCollectionQuery, IReadOnlyList<CollectionItemDto>>
{
    private readonly ICollectionRepository _collectionRepository;
    private readonly IMapper _mapper;

    public GetMyCollectionQueryHandler(ICollectionRepository collectionRepository, IMapper mapper)
    {
        _collectionRepository = collectionRepository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<CollectionItemDto>> Handle(GetMyCollectionQuery request, CancellationToken cancellationToken)
    {
        var collectionItems = await _collectionRepository.GetUserCollectionAsync(request.UserId);

        return _mapper.Map<IReadOnlyList<CollectionItemDto>>(collectionItems);
    }
}
