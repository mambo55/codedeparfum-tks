using CodeDeParfum.Domain.Entities;
using CodeDeParfum.Domain.Interfaces;
using MediatR;

namespace CodeDeParfum.Application.Features.Collections.Commands.CreateCollection;

public class AddToCollectionCommandHandler : IRequestHandler<AddToCollectionCommand, Guid>
{
    private readonly ICollectionRepository _collectionRepository;

    public AddToCollectionCommandHandler(ICollectionRepository collectionRepository)
    {
        _collectionRepository = collectionRepository;
    }

    public async Task<Guid> Handle(AddToCollectionCommand request, CancellationToken cancellationToken)
    {

        var existingItem = await _collectionRepository.GetUserCollectionItemAsync(request.UserId, request.PerfumeId);

        if (existingItem != null)
        {

            existingItem.Status = request.Status;
            existingItem.UpdatedAt = DateTime.UtcNow;

            await _collectionRepository.UpdateAsync(existingItem);
            return existingItem.Id;
        }

        var newItem = new Collection
        {
            PerfumeId = request.PerfumeId,
            UserId = request.UserId,
            Status = request.Status,
            CreatedAt = DateTime.UtcNow
        };

        await _collectionRepository.AddAsync(newItem);

        return newItem.Id;
    }
}