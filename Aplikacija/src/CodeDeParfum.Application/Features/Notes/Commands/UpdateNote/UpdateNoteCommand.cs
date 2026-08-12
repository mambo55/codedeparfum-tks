using CodeDeParfum.Domain.Enums;
using MediatR;

namespace CodeDeParfum.Application.Features.Notes.Commands.UpdateNote;

public class UpdateNoteCommand : IRequest<bool>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}