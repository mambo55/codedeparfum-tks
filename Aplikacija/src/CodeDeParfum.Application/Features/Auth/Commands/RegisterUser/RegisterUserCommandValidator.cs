using FluentValidation;

namespace CodeDeParfum.Application.Features.Auth.Commands.RegisterUser;

public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserCommandValidator()
    {

        RuleFor(v => v.Email)
            .NotEmpty().WithMessage("Email je obavezan.")
            .EmailAddress().WithMessage("Email mora biti u ispravnom formatu.");

        RuleFor(v => v.Password)
            .NotEmpty().WithMessage("Lozinka je obavezna.")
            .MinimumLength(6).WithMessage("Lozinka mora imati najmanje 6 karaktera.")
            .Matches("[A-Z]").WithMessage("Lozinka mora sadržati bar jedno veliko slovo.")
            .Matches("[a-z]").WithMessage("Lozinka mora sadržati bar jedno malo slovo.")
            .Matches("[0-9]").WithMessage("Lozinka mora sadržati bar jedan broj.");

        RuleFor(v => v.DisplayName)
            .NotEmpty().WithMessage("Korisničko ime (nadimak) je obavezno.")
            .MaximumLength(50).WithMessage("Korisničko ime ne sme biti duže od 50 karaktera.");
    }
}