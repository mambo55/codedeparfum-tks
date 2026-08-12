using CodeDeParfum.Application.Features.Reviews.Commands;
using CodeDeParfum.Application.Features.Reviews.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CodeDeParfum.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize] 
public class ReviewController : ControllerBase
{
    private readonly ISender _sender;
    public ReviewController(ISender sender)
    {
        _sender = sender;
    }
    [HttpPost]
    public async Task<IActionResult> AddReview([FromBody] AddReviewCommand command)
    {

        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        if (string.IsNullOrEmpty(userIdString))
        {
            return Unauthorized("Nije moguće pronaći korisnika iz tokena.");
        }

        command.UserId = Guid.Parse(userIdString);
        var reviewId = await _sender.Send(command);

        return Ok(new { ReviewId = reviewId, Message = "Recenzija je uspešno dodata." });
    }

    [HttpGet("{perfumeId}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetReviews(Guid perfumeId)
    {
        var query = new GetReviewsForPerfumeQuery(perfumeId);
        
        var reviews = await _sender.Send(query);

        return Ok(reviews);
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteReview(Guid id)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdString)) return Unauthorized();

        var isAdminOrMod = User.IsInRole("Admin") || User.IsInRole("Moderator");
        var isAdmin = User.IsInRole("Admin");

        var command = new DeleteReviewCommand
        {
            ReviewId = id,
            UserId = Guid.Parse(userIdString),
            IsAdminOrModerator = isAdminOrMod,
            IsAdmin = isAdmin
        };

        var result = await _sender.Send(command);

        if (!result) return Forbid("Nemate pravo da obrišete ovu recenziju ili ona ne postoji.");

        return Ok(new { Message = "Recenzija uspešno obrisana." });
    }
}