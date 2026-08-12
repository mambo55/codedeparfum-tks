using MediatR;
namespace CodeDeParfum.Application.Features.Notes.Commands.DeleteNote;

public class DeleteNoteCommand : IRequest<bool>
{
    public Guid Id { get; set; }
    public DeleteNoteCommand(Guid id) => Id = id;
}