using FluentValidation;

namespace CodeDeParfum.Application.Features.Collections.Commands.CreateCollection;

public class AddToCollectionCommandValidator : AbstractValidator<AddToCollectionCommand>
{
    public AddToCollectionCommandValidator()
    {

        RuleFor(x => x.PerfumeId)
            .NotEmpty().WithMessage("Morate izabrati parfem.");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Nevalidan status kolekcije.");
    }
}