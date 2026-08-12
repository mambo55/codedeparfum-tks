using AutoMapper;
using CodeDeParfum.Application.DTOs;
using CodeDeParfum.Domain.Entities;
using CodeDeParfum.Domain.Interfaces;
using MediatR;

namespace CodeDeParfum.Application.Features.Common.Queries;

public class GetAllBrandsQuery : IRequest<IReadOnlyList<BrandDto>> { }

public class GetAllBrandsQueryHandler : IRequestHandler<GetAllBrandsQuery, IReadOnlyList<BrandDto>>
{
    private readonly IRepository<Brand> _brandRepository;
    private readonly IMapper _mapper;

    public GetAllBrandsQueryHandler(IRepository<Brand> brandRepo, IMapper mapper)
    {
        _brandRepository = brandRepo;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<BrandDto>> Handle(GetAllBrandsQuery request, CancellationToken cancellationToken)
    {
        var brands = await _brandRepository.GetAllAsync();
        return _mapper.Map<IReadOnlyList<BrandDto>>(brands);
    }
}