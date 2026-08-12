using CodeDeParfum.Application.Features.Collections.Commands;
using CodeDeParfum.Application.Features.Collections.Commands.CreateCollection;
using CodeDeParfum.Application.Features.Collections.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CodeDeParfum.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CollectionController : ControllerBase
{
    private readonly ISender _sender;

    public CollectionController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<IActionResult> AddToCollection([FromBody] AddToCollectionCommand command)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userIdString))
        {
            return Unauthorized("Nije moguće pronaći korisnika iz tokena.");
        }

        command.UserId = Guid.Parse(userIdString);

        var collectionItemId = await _sender.Send(command);

        return Ok(new
        {
            CollectionItemId = collectionItemId,
            Message = "Parfem je uspešno dodat u kolekciju."
        });
    }

    [HttpGet]
    public async Task<IActionResult> GetMyCollection()
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdString)) return Unauthorized();

        var query = new GetMyCollectionQuery(Guid.Parse(userIdString));
        var collection = await _sender.Send(query);

        return Ok(collection);
    }

    [HttpDelete("{perfumeId:guid}")]
    public async Task<IActionResult> RemoveFromCollection(Guid perfumeId)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdString)) return Unauthorized();

        var command = new RemoveFromCollectionCommand(Guid.Parse(userIdString), perfumeId);
        var success = await _sender.Send(command);

        if (!success)
        {
            return NotFound("Parfem nije pronađen u kolekciji.");
        }

        return NoContent();
    }
}