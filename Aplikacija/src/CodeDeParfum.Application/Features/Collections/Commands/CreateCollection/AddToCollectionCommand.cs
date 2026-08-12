using CodeDeParfum.Domain.Enums;
using MediatR;

namespace CodeDeParfum.Application.Features.Collections.Commands.CreateCollection;

public class AddToCollectionCommand : IRequest<Guid>
{
    public Guid PerfumeId { get; set; }

    public CollectionStatus Status { get; set; }

    public Guid UserId { get; set; }
}