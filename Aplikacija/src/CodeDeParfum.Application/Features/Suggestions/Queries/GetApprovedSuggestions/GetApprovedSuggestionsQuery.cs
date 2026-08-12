using CodeDeParfum.Application.DTOs;
using MediatR;

namespace CodeDeParfum.Application.Features.Suggestions.Queries.GetApprovedSuggestions;

public class GetApprovedSuggestionsQuery : IRequest<List<PerfumeSuggestionDto>>
{
}
