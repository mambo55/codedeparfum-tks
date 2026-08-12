using AutoMapper;
using CodeDeParfum.Application.DTOs;
using CodeDeParfum.Domain.Interfaces;
using MediatR;

namespace CodeDeParfum.Application.Features.Suggestions.Queries.GetPendingSuggestions;

public class GetPendingSuggestionsQueryHandler : IRequestHandler<GetPendingSuggestionsQuery, List<PerfumeSuggestionDto>>
{
    private readonly IPerfumeSuggestionRepository _suggestionRepository;
    private readonly IMapper _mapper;

    public GetPendingSuggestionsQueryHandler(IPerfumeSuggestionRepository suggestionRepository, IMapper mapper)
    {
        _suggestionRepository = suggestionRepository;
        _mapper = mapper;
    }

    public async Task<List<PerfumeSuggestionDto>> Handle(GetPendingSuggestionsQuery request, CancellationToken cancellationToken)
    {
        var suggestionsDb = await _suggestionRepository.GetPendingSuggestionsAsync(cancellationToken);
        
        return _mapper.Map<List<PerfumeSuggestionDto>>(suggestionsDb);
    }
}
