using CodeDeParfum.Application.DTOs;
using MediatR;

namespace CodeDeParfum.Application.Features.Suggestions.Queries.GetPendingSuggestions;

public class GetPendingSuggestionsQuery : IRequest<List<PerfumeSuggestionDto>>
{
}
