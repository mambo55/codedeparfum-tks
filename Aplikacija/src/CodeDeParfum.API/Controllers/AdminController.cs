using CodeDeParfum.Application.Features.Perfumes.Commands.CreatePerfume;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CodeDeParfum.Application.Features.Perfumes.Commands.DeletePerfume;
using CodeDeParfum.Application.Features.Perfumes.Commands.UpdatePerfume;
using CodeDeParfum.Application.Features.Brands.Commands.CreateBrand;
using CodeDeParfum.Application.Features.Brands.Commands.DeleteBrand;
using CodeDeParfum.Application.Features.Brands.Commands.UpdateBrand;
using CodeDeParfum.Application.Features.Notes.Commands.CreateNote;
using CodeDeParfum.Application.Features.Notes.Commands.DeleteNote;
using CodeDeParfum.Application.Features.Notes.Commands.UpdateNote;
using CodeDeParfum.Application.Features.Suggestions.Queries.GetApprovedSuggestions;
using CodeDeParfum.Application.Features.Suggestions.Commands.CreatePerfumeFromSuggestion;


namespace CodeDeParfum.API.Controllers;

[ApiController]
[Route("api/[controller]")]

[Authorize(Roles = "Admin")] 
public class AdminController : ControllerBase
{
    private readonly ISender _sender;

    public AdminController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost("perfumes")]
    public async Task<IActionResult> CreatePerfume([FromBody] CreatePerfumeCommand command)
    {

        var newPerfumeId = await _sender.Send(command);


        return Created("", new { id = newPerfumeId, message = "Parfem je uspešno kreiran!" });
    }

    [HttpDelete("perfumes/{id:guid}")]
    public async Task<IActionResult> DeletePerfume(Guid id)
    {
        var command = new DeletePerfumeCommand(id);
        var isSuccess = await _sender.Send(command);

        if (!isSuccess)
        {

            return NotFound(new { message = "Parfem nije pronađen." });
        }


        return NoContent();
    }

    [HttpPut("perfumes/{id:guid}")]
    public async Task<IActionResult> UpdatePerfume(Guid id, [FromBody] UpdatePerfumeCommand command)
    {

        if (id != command.Id)
        {
            return BadRequest(new { message = "ID u putanji i ID u telu zahteva se ne poklapaju." });
        }

        var isSuccess = await _sender.Send(command);

        if (!isSuccess)
        {
            return NotFound(new { message = "Parfem nije pronađen." });
        }

        return NoContent();
    }


    [HttpPost("brands")]
    public async Task<IActionResult> CreateBrand([FromBody] CreateBrandCommand command)
    {
        var id = await _sender.Send(command);
        return Created("", new { id = id, message = "Brend je uspešno kreiran." });
    }

    [HttpDelete("brands/{id:guid}")]
    public async Task<IActionResult> DeleteBrand(Guid id)
    {
        var isSuccess = await _sender.Send(new DeleteBrandCommand(id));
        if (!isSuccess) return NotFound(new { message = "Brend nije pronađen." });
        return NoContent();
    }

    [HttpPut("brands/{id:guid}")]
    public async Task<IActionResult> UpdateBrand(Guid id, [FromBody] UpdateBrandCommand command)
    {
        if (id != command.Id) return BadRequest(new { message = "ID mismatch." });
        
        var isSuccess = await _sender.Send(command);
        if (!isSuccess) return NotFound(new { message = "Brend nije pronađen." });
        
        return NoContent();
    }


    [HttpPost("notes")]
    public async Task<IActionResult> CreateNote([FromBody] CreateNoteCommand command)
    {
        var id = await _sender.Send(command);
        return Created("", new { id = id, message = "Nota je uspešno kreirana." });
    }

    [HttpDelete("notes/{id:guid}")]
    public async Task<IActionResult> DeleteNote(Guid id)
    {
        var isSuccess = await _sender.Send(new DeleteNoteCommand(id));
        if (!isSuccess) return NotFound(new { message = "Nota nije pronađena." });
        return NoContent();
    }

    [HttpPut("notes/{id:guid}")]
    public async Task<IActionResult> UpdateNote(Guid id, [FromBody] UpdateNoteCommand command)
    {
        if (id != command.Id) return BadRequest(new { message = "ID mismatch." });
        
        var isSuccess = await _sender.Send(command);
        if (!isSuccess) return NotFound(new { message = "Nota nije pronađena." });
        
        return NoContent();
    }

    [HttpGet("approved-suggestions")]
    public async Task<IActionResult> GetApprovedSuggestions()
    {
        var suggestions = await _sender.Send(new GetApprovedSuggestionsQuery());
        return Ok(suggestions);
    }

    [HttpPost("create-from-suggestion")]
    public async Task<IActionResult> CreatePerfumeFromSuggestion([FromBody] CreatePerfumeFromSuggestionCommand command)
    {
        var result = await _sender.Send(command);
        if (!result) return NotFound(new { message = "Predlog nije pronađen ili je već obrađen." });

        return Ok(new { message = "Parfem je uspešno kreiran iz predloga." });
    }
}