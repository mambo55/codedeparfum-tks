using FluentValidation;

namespace CodeDeParfum.Application.Features.Reviews.Commands;

public class AddReviewCommandValidator : AbstractValidator<AddReviewCommand>
{
    public AddReviewCommandValidator()
    {

        RuleFor(x => x.Rating)
            .InclusiveBetween(1, 5)
            .WithMessage("Ocena mora biti između 1 i 5.");

        RuleFor(x => x.Comment)
            .NotEmpty().WithMessage("Komentar je obavezan.")
            .MaximumLength(1000).WithMessage("Komentar ne sme biti duži od 1000 karaktera.");

        RuleFor(x => x.PerfumeId)
            .NotEmpty().WithMessage("Morate izabrati parfem.");
    }
}