using FluentValidation;

namespace CodeDeParfum.Application.Features.Perfumes.Commands.CreatePerfume;

public class CreatePerfumeCommandValidator : AbstractValidator<CreatePerfumeCommand>
{
    public CreatePerfumeCommandValidator()
    {
        RuleFor(v => v.Name)
            .NotEmpty().WithMessage("Ime parfema je obavezno.")
            .MaximumLength(100).WithMessage("Ime parfema ne sme biti duže od 100 karaktera.");

        RuleFor(v => v.Year)

            .LessThanOrEqualTo(DateTime.Now.Year).WithMessage("Godina proizvodnje ne može biti u budućnosti.")
            .GreaterThan(1700).WithMessage("Godina proizvodnje mora biti veća od 1700.");

        RuleFor(v => v.BrandId)

            .NotEmpty().WithMessage("Parfem mora biti vezan za brend.");
    }
}