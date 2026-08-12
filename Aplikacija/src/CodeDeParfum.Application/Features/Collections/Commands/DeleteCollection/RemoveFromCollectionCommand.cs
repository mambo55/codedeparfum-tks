using CodeDeParfum.Domain.Interfaces;
using MediatR;

namespace CodeDeParfum.Application.Features.Collections.Commands;

public class RemoveFromCollectionCommand : IRequest<bool>
{
    public Guid UserId { get; set; }
    public Guid PerfumeId { get; set; }

    public RemoveFromCollectionCommand(Guid userId, Guid perfumeId)
    {
        UserId = userId;
        PerfumeId = perfumeId;
    }
}

public class RemoveFromCollectionCommandHandler : IRequestHandler<RemoveFromCollectionCommand, bool>
{
    private readonly ICollectionRepository _collectionRepository;

    public RemoveFromCollectionCommandHandler(ICollectionRepository collectionRepository)
    {
        _collectionRepository = collectionRepository;
    }

    public async Task<bool> Handle(RemoveFromCollectionCommand request, CancellationToken cancellationToken)
    {
        var existingItem = await _collectionRepository.GetUserCollectionItemAsync(request.UserId, request.PerfumeId);

        if (existingItem == null)
        {
            return false;
        }

        await _collectionRepository.DeleteAsync(existingItem);
        
        return true;
    }
}
