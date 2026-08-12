using CodeDeParfum.Application.Features.Common.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CodeDeParfum.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BrandsController : ControllerBase
{
    private readonly ISender _sender;

    public BrandsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllBrands()
    {
        var brands = await _sender.Send(new GetAllBrandsQuery());
        return Ok(brands);
    }
}