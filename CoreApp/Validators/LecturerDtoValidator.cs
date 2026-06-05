using FluentValidation;

namespace CoreApp.Validators;

public class LecturerCreateDtoValidator : AbstractValidator<LecturerCreateDto>
{
    public LecturerCreateDtoValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("Imię jest wymagane.")
            .MaximumLength(100).WithMessage("Imię nie może przekraczać 100 znaków.")
            .Matches(@"^[\p{L}\s\-]+$").WithMessage("Imię zawiera niedozwolone znaki.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Nazwisko jest wymagane.")
            .MaximumLength(200).WithMessage("Nazwisko nie może przekraczać 200 znaków.")
            .Matches(@"^[\p{L}\s\-]+$").WithMessage("Nazwisko zawiera niedozwolone znaki.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email jest wymagany.")
            .EmailAddress().WithMessage("Nieprawidłowy format adresu email.")
            .MaximumLength(200);

        RuleFor(x => x.NationalId)
            .MaximumLength(20).WithMessage("Numer dowodu nie może przekraczać 20 znaków.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Tytuł jest wymagany.")
            .MaximumLength(100).WithMessage("Tytuł nie może przekraczać 100 znaków.");

        RuleFor(x => x.Faculty)
            .NotEmpty().WithMessage("Wydział jest wymagany.")
            .MaximumLength(200).WithMessage("Wydział nie może przekraczać 200 znaków.");
    }
}

public class LecturerUpdateDtoValidator : AbstractValidator<LecturerUpdateDto>
{
    public LecturerUpdateDtoValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Musisz podać poprawne ID wykładowcy.");

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("Imię jest wymagane.")
            .MaximumLength(100).WithMessage("Imię nie może przekraczać 100 znaków.")
            .Matches(@"^[\p{L}\s\-]+$").WithMessage("Imię zawiera niedozwolone znaki.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Nazwisko jest wymagane.")
            .MaximumLength(200).WithMessage("Nazwisko nie może przekraczać 200 znaków.")
            .Matches(@"^[\p{L}\s\-]+$").WithMessage("Nazwisko zawiera niedozwolone znaki.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email jest wymagany.")
            .EmailAddress().WithMessage("Nieprawidłowy format adresu email.")
            .MaximumLength(200);

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Tytuł jest wymagany.")
            .MaximumLength(100).WithMessage("Tytuł nie może przekraczać 100 znaków.");

        RuleFor(x => x.Faculty)
            .NotEmpty().WithMessage("Wydział jest wymagany.")
            .MaximumLength(200).WithMessage("Wydział nie może przekraczać 200 znaków.");
    }
}
