using FluentValidation;

namespace CodeDeParfum.Application.Features.Collections.Commands.DelateCollection;

public class DeleteFromCollectionCommandValidator : AbstractValidator<RemoveFromCollectionCommand>
{
    public DeleteFromCollectionCommandValidator()
    {
        RuleFor(x => x.PerfumeId)
            .NotEmpty().WithMessage("Morate proslediti ispravan ID parfema za brisanje.");
    }
}