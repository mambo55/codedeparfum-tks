using FluentValidation;

namespace CodeDeParfum.Application.Features.Suggestions.Commands.CreateSuggestion;

public class CreateSuggestionCommandValidator : AbstractValidator<CreateSuggestionCommand>
{
    public CreateSuggestionCommandValidator()
    {
        RuleFor(x => x.PerfumeName)
            .NotEmpty().WithMessage("Ime parfema je obavezno.")
            .MaximumLength(100).WithMessage("Ime parfema ne sme biti duže od 100 karaktera.");

        RuleFor(x => x.BrandName)
            .NotEmpty().WithMessage("Ime brenda je obavezno.")
            .MaximumLength(100).WithMessage("Ime brenda ne sme biti duže od 100 karaktera.");

        RuleFor(x => x.Year)
            .InclusiveBetween(1800, DateTime.UtcNow.Year)
            .WithMessage($"Godina proizvodnje mora biti između 1800 i {DateTime.UtcNow.Year}.");
    }
}
