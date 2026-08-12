using CodeDeParfum.Domain.Interfaces;
using MediatR;

namespace CodeDeParfum.Application.Features.Perfumes.Commands.DeletePerfume;

public class DeletePerfumeCommandHandler : IRequestHandler<DeletePerfumeCommand, bool>
{
    private readonly IPerfumeRepository _perfumeRepository;

    public DeletePerfumeCommandHandler(IPerfumeRepository perfumeRepository)
    {
        _perfumeRepository = perfumeRepository;
    }

    public async Task<bool> Handle(DeletePerfumeCommand request, CancellationToken cancellationToken)
    {

        var perfume = await _perfumeRepository.GetByIdAsync(request.Id);

        if (perfume == null)
        {
            return false;
        }

        await _perfumeRepository.DeleteAsync(perfume);

        return true;
    }
}