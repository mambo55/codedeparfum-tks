using CodeDeParfum.Application.Features.Perfumes.Queries.GetPerfumeById;
using CodeDeParfum.Application.Features.Perfumes.Queries.SearchPerfumes;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CodeDeParfum.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PerfumesController : ControllerBase
{
    private readonly ISender _sender;

    public PerfumesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<IActionResult> GetPerfumes([FromQuery] SearchPerfumesQuery query)
    {
        var perfumes = await _sender.Send(query);
        return Ok(perfumes);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetPerfumeById(Guid id)
    {
        var query = new GetPerfumeByIdQuery(id);
        var perfume = await _sender.Send(query);

        if (perfume == null)
        {
            return NotFound(new { message = "Parfem nije pronađen." });
        }

        return Ok(perfume);
    }
}