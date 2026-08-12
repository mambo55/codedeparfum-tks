using CodeDeParfum.Domain.Entities;
using CodeDeParfum.Domain.Interfaces;
using MediatR;

namespace CodeDeParfum.Application.Features.Brands.Commands.UpdateBrand;

public class UpdateBrandCommandHandler : IRequestHandler<UpdateBrandCommand, bool>
{
    private readonly IRepository<Brand> _brandRepository;

    public UpdateBrandCommandHandler(IRepository<Brand> brandRepository)
    {
        _brandRepository = brandRepository;
    }

    public async Task<bool> Handle(UpdateBrandCommand request, CancellationToken cancellationToken)
    {
        var brand = await _brandRepository.GetByIdAsync(request.Id);
        if (brand == null) return false;

        brand.Name = request.Name;

        brand.UpdatedAt = DateTime.UtcNow;

        await _brandRepository.UpdateAsync(brand);
        return true;
    }
}