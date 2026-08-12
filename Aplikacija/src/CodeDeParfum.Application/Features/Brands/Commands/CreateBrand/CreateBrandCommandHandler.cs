using CodeDeParfum.Domain.Entities;
using CodeDeParfum.Domain.Interfaces;
using MediatR;

namespace CodeDeParfum.Application.Features.Brands.Commands.CreateBrand;

public class CreateBrandCommandHandler : IRequestHandler<CreateBrandCommand, Guid>
{

    private readonly IRepository<Brand> _brandRepository;

    public CreateBrandCommandHandler(IRepository<Brand> brandRepository)
    {
        _brandRepository = brandRepository;
    }

    public async Task<Guid> Handle(CreateBrandCommand request, CancellationToken cancellationToken)
    {
        var brand = new Brand
        {
            Name = request.Name
        };

        var createdBrand = await _brandRepository.AddAsync(brand);
        return createdBrand.Id;
    }
}