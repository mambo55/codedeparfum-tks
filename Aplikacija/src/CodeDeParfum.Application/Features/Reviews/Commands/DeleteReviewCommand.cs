using MediatR;
using System;

namespace CodeDeParfum.Application.Features.Reviews.Commands;

public class DeleteReviewCommand : IRequest<bool>
{
    public Guid ReviewId { get; set; }
    public Guid UserId { get; set; }
    public bool IsAdminOrModerator { get; set; }
    public bool IsAdmin { get; set; }
}
