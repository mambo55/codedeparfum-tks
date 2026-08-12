using MediatR;

namespace CodeDeParfum.Application.Features.Reviews.Commands;

public class AddReviewCommand : IRequest<Guid>
{
    public Guid PerfumeId { get; set; }
    
    public int Rating { get; set; }
    
    public string Comment { get; set; } = string.Empty;

    public Guid UserId { get; set; }
}