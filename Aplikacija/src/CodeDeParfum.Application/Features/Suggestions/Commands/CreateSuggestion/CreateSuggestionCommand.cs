using MediatR;

namespace CodeDeParfum.Application.Features.Suggestions.Commands.CreateSuggestion;

public class CreateSuggestionCommand : IRequest<Guid>
{
    public Guid UserId { get; set; }
    public string PerfumeName { get; set; } = string.Empty;
    public string BrandName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Notes { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
}
