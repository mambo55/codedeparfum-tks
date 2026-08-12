using FluentValidation;

namespace CodeDeParfum.Application.Features.Notes.Commands.CreateNote;

public class CreateNoteCommandValidator : AbstractValidator<CreateNoteCommand>
{
    public CreateNoteCommandValidator()
    {
        RuleFor(v => v.Name).NotEmpty().MaximumLength(50);
    }
}