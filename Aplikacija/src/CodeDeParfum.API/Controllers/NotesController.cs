using CodeDeParfum.Application.Features.Common.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CodeDeParfum.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotesController : ControllerBase
{
    private readonly ISender _sender;

    public NotesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllNotes()
    {
        var notes = await _sender.Send(new GetAllNotesQuery());
        return Ok(notes);
    }
}