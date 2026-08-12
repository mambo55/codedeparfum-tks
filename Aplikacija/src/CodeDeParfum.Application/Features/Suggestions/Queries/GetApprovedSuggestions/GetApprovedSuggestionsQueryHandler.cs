using AutoMapper;
using CodeDeParfum.Application.DTOs;
using CodeDeParfum.Domain.Interfaces;
using MediatR;

namespace CodeDeParfum.Application.Features.Suggestions.Queries.GetApprovedSuggestions;

public class GetApprovedSuggestionsQueryHandler : IRequestHandler<GetApprovedSuggestionsQuery, List<PerfumeSuggestionDto>>
{
    private readonly IPerfumeSuggestionRepository _suggestionRepository;
    private readonly IMapper _mapper;

    public GetApprovedSuggestionsQueryHandler(IPerfumeSuggestionRepository suggestionRepository, IMapper mapper)
    {
        _suggestionRepository = suggestionRepository;
        _mapper = mapper;
    }

    public async Task<List<PerfumeSuggestionDto>> Handle(GetApprovedSuggestionsQuery request, CancellationToken cancellationToken)
    {
        var suggestionsDb = await _suggestionRepository.GetApprovedSuggestionsAsync(cancellationToken);
        
        return _mapper.Map<List<PerfumeSuggestionDto>>(suggestionsDb);
    }
}
