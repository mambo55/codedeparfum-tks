using MediatR;
namespace CodeDeParfum.Application.Features.Brands.Commands.CreateBrand;

public class CreateBrandCommand : IRequest<Guid>
{
    public string Name { get; set; } = string.Empty;
}