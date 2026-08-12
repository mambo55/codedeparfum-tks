using MediatR;

namespace CodeDeParfum.Application.Features.Perfumes.Commands.DeletePerfume;

public class DeletePerfumeCommand : IRequest<bool>
{
    public Guid Id { get; set; }

    public DeletePerfumeCommand(Guid id)
    {
        Id = id;
    }
}