using CodeDeParfum.Application.Features.Suggestions.Commands.ApproveSuggestion;
using CodeDeParfum.Application.Features.Suggestions.Commands.CreateSuggestion;
using CodeDeParfum.Application.Features.Suggestions.Commands.RejectSuggestion;
using CodeDeParfum.Application.Features.Suggestions.Queries.GetPendingSuggestions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CodeDeParfum.API.Controllers;

public class ApproveSuggestionDto
{
    public string Description { get; set; } = string.Empty;
}

[Route("api/[controller]")]
[ApiController]
public class SuggestionController : ControllerBase
{
    private readonly ISender _sender;

    public SuggestionController(ISender sender)
    {
        _sender = sender;
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreateSuggestion([FromBody] CreateSuggestionCommand command)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdString))
        {
            return Unauthorized("Nije moguće pronaći korisnika iz tokena.");
        }

        command.UserId = Guid.Parse(userIdString);

        var suggestionId = await _sender.Send(command);

        return Ok(new { SuggestionId = suggestionId, Message = "Predlog je uspešno poslat i čeka odobrenje moderatora." });
    }

    [Authorize(Roles = "Admin,Moderator")]
    [HttpGet("pending")]
    public async Task<IActionResult> GetPendingSuggestions()
    {
        var suggestions = await _sender.Send(new GetPendingSuggestionsQuery());
        return Ok(suggestions);
    }

    [Authorize(Roles = "Admin,Moderator")]
    [HttpPost("{id}/approve")]
    public async Task<IActionResult> ApproveSuggestion(Guid id, [FromBody] ApproveSuggestionDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Description)) return BadRequest("Opis je obavezan.");

        var result = await _sender.Send(new ApproveSuggestionCommand { SuggestionId = id, Description = dto.Description });
        if (!result) return NotFound("Predlog nije pronađen ili je već obrađen.");

        return Ok(new { Message = "Predlog je odobren i parfem je dodat u bazu." });
    }

    [Authorize(Roles = "Admin,Moderator")]
    [HttpPost("{id}/reject")]
    public async Task<IActionResult> RejectSuggestion(Guid id)
    {
        var result = await _sender.Send(new RejectSuggestionCommand { SuggestionId = id });
        if (!result) return NotFound("Predlog nije pronađen ili je već obrađen.");

        return Ok(new { Message = "Predlog je odbijen." });
    }
}
