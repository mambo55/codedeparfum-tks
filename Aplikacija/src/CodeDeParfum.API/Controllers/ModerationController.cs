using CodeDeParfum.Application.Features.Moderation.Commands.BanUser;
using CodeDeParfum.Application.Features.Moderation.Commands.ReportReview;
using CodeDeParfum.Application.Features.Moderation.Commands.ResolveReport;
using CodeDeParfum.Application.Features.Moderation.Queries.GetBanRequests;
using CodeDeParfum.Application.Features.Moderation.Queries.GetPendingReports;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CodeDeParfum.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ModerationController : ControllerBase
{
    private readonly ISender _sender;

    public ModerationController(ISender sender)
    {
        _sender = sender;
    }

    [Authorize]
    [HttpPost("report-review")]
    public async Task<IActionResult> ReportReview([FromBody] ReportReviewCommand command)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdString)) return Unauthorized();

        command.ReporterId = Guid.Parse(userIdString);
        var reportId = await _sender.Send(command);

        return Ok(new { ReportId = reportId, Message = "Recenzija je uspešno prijavljena moderatorima." });
    }

    [Authorize(Roles = "Admin,Moderator")]
    [HttpGet("reports")]
    public async Task<IActionResult> GetPendingReports()
    {
        var reports = await _sender.Send(new GetPendingReportsQuery());
        return Ok(reports);
    }

    [Authorize(Roles = "Admin,Moderator")]
    [HttpPost("reports/resolve")]
    public async Task<IActionResult> ResolveReport([FromBody] ResolveReportCommand command)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdString)) return Unauthorized();

        command.ModeratorId = Guid.Parse(userIdString);

        var result = await _sender.Send(command);
        if (!result) return NotFound("Prijava nije pronađena ili je već rešena.");

        return Ok(new { Message = "Prijava je uspešno rešena." });
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("ban-requests")]
    public async Task<IActionResult> GetBanRequests()
    {
        var requests = await _sender.Send(new GetBanRequestsQuery());
        return Ok(requests);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("ban-requests/resolve")]
    public async Task<IActionResult> ResolveBanRequest([FromBody] BanUserCommand command)
    {
        var result = await _sender.Send(command);
        if (!result) return NotFound("Zahtev za ban nije pronađen ili je već rešen.");

        return Ok(new { Message = "Korisnik je uspešno sankcionisan." });
    }
}
