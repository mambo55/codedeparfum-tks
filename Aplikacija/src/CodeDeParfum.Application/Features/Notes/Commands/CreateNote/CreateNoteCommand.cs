using CodeDeParfum.Domain.Enums;
using MediatR;

namespace CodeDeParfum.Application.Features.Notes.Commands.CreateNote;

public class CreateNoteCommand : IRequest<Guid>
{
    public string Name { get; set; } = string.Empty;
}